using System.Collections.Generic;
using Godot;
using NovelEngine.Commands;
using NovelEngine.Data;
using NovelEngine.Managers;

namespace NovelEngine
{
    /// <summary>
    /// Main game loop - executes script commands sequentially.
    /// 主游戏循环 - 按序执行脚本命令。
    /// Controls dialogue flow, choices, branching, and coordinates all managers.
    /// 控制对话流程、选项、分支，并协调所有管理器。
    /// </summary>
    public partial class ScriptPlayer : Node
    {
        // ==================== Block search result types / 块搜索结果类型 ====================
        private enum BlockSearchResult { ElseIf, Else, EndIf, NotFound }

        private struct BlockMatch
        {
            public BlockSearchResult Type;
            public int Index;
            public BlockMatch(BlockSearchResult type, int index)
            {
                Type = type;
                Index = index;
            }
        }

        // ==================== Managers / 管理器 ====================
        private DialogueBox dialogueBox;
        private BackgroundManager backgroundManager;
        private AudioManager audioManager;
        private ChoiceUI choiceUI;
        private NotificationManager notificationManager;
        private TimerManager timerManager;
        private FadeController fadeController;
        private ShakeController shakeController;
        private CharacterManager characterManager;
        private VideoManager videoManager;

        // ==================== Script execution state / 脚本执行状态 ====================
        private List<ScriptCommand> commands = new();
        private VariableManager variableManager = new();
        private Dictionary<string, int> labelMap = new();
        private int currentIndex = 0;
        private bool waitingChoice = false;
        private ChoiceCommand currentChoice;
        private Stack<bool> branchTakenStack = new();
        private Stack<int> callStack = new();

        // ==================== Wait state / 等待状态 ====================
        private bool isWaiting = false;
        private float waitRemaining = 0f;

        public override void _Ready()
        {
            // Initialize all manager references / 初始化所有管理器引用
            dialogueBox = GetNode<DialogueBox>("DialogueBox");
            backgroundManager = GetNode<BackgroundManager>("BackgroundManager");
            audioManager = GetNode<AudioManager>("AudioManager");
            choiceUI = GetNode<ChoiceUI>("ChoiceManager/ChoiceUi");
            notificationManager = GetNode<NotificationManager>("NotificationManager");
            timerManager = GetNode<TimerManager>("TimerManager");
            fadeController = GetNode<FadeController>("FadeLayer");
            shakeController = GetNode<ShakeController>("ShakeController");
            characterManager = GetNode<CharacterManager>("CharacterManager/CharacterLayer");
            videoManager = GetNode<VideoManager>("VideoManager");

            // Listen for choice selection / 监听选项选择
            choiceUI.ChoiceSelected += OnChoiceSelected;

            // Load character & portrait databases from JSON / 从JSON加载角色和立绘数据库
            CharacterDatabase.Instance.LoadFromJson(EngineConfig.CharacterDatabasePath);
            PortraitDatabase.Instance.LoadFromJson(EngineConfig.PortraitDatabasePath);

            // Load script / 加载剧本
            ScriptLoader loader = new ScriptLoader();
            commands = loader.Load("demo_script.txt");
            BuildLabelMap();

            GD.Print($"[ScriptPlayer] Loaded {commands.Count} commands");
            ExecuteCurrentCommand();
        }

        // ==================== Main execution loop / 主执行循环 ====================

        /// <summary>
        /// Execute commands sequentially until a blocking command is hit.
        /// 顺序执行命令，直到遇到阻塞命令。
        /// </summary>
        private void ExecuteCurrentCommand()
        {
            while (currentIndex < commands.Count)
            {
                ScriptCommand command = commands[currentIndex];
                GD.Print($"[ScriptPlayer] Index={currentIndex}  {command.GetType().Name}");

                switch (command)
                {
                    // === Blocking commands / 阻塞命令 ===
                    case DialogueCommand dialogue:
                        ExecuteDialogue(dialogue);
                        return;

                    case WaitCommand wait:
                        ExecuteWait(wait);
                        return;

                    case ChoiceCommand choice:
                        ExecuteChoice(choice);
                        return;

                    // === Non-blocking: Background & Visual / 非阻塞：背景与视觉 ===
                    case BackgroundCommand background:
                        ExecuteBackground(background);
                        currentIndex++;
                        continue;

                    // === Non-blocking: Audio / 非阻塞：音频 ===
                    case BgmCommand bgm:
                        ExecuteBgm(bgm);
                        currentIndex++;
                        continue;

                    case CvCommand cv:
                        ExecuteCV(cv);
                        currentIndex++;
                        continue;

                    case StopBgmCommand:
                        audioManager.StopBgm();
                        currentIndex++;
                        continue;

                    case StopCvCommand:
                        audioManager.StopCV();
                        currentIndex++;
                        continue;

                    case VolumeBgmCommand volBgm:
                        audioManager.SetBGMVolume(volBgm.VolumeDb);
                        currentIndex++;
                        continue;

                    case VolumeCvCommand volCv:
                        audioManager.SetCVVolume(volCv.VolumeDb);
                        currentIndex++;
                        continue;

                    // === Non-blocking: Character / 非阻塞：角色 ===
                    case ShowCommand show:
                        ExecuteShow(show);
                        currentIndex++;
                        continue;

                    case ExpressionCommand expr:
                        ExecuteExpression(expr);
                        currentIndex++;
                        continue;

                    case HideCommand hideCmd:
                        ExecuteHide(hideCmd);
                        currentIndex++;
                        continue;

                    case ClearCommand clearCmd:
                        ExecuteClear(clearCmd);
                        currentIndex++;
                        continue;

                    // === Non-blocking: Effects / 非阻塞：特效 ===
                    case FadeCommand fade:
                        ExecuteFade(fade);
                        currentIndex++;
                        continue;

                    case ShakeCommand shake:
                        ExecuteShake(shake);
                        currentIndex++;
                        continue;

                    // === Non-blocking: Timer / 非阻塞：计时器 ===
                    case TimeCommand time:
                        ExecuteTime(time);
                        currentIndex++;
                        continue;

                    // === Non-blocking: Flow / 非阻塞：流程控制 ===
                    case LabelCommand:
                        currentIndex++;
                        continue;

                    case JumpCommand jump:
                        ExecuteJump(jump);
                        continue;

                    case SetCommand set:
                        ExecuteSet(set);
                        currentIndex++;
                        continue;

                    case IfCommand ifCmd:
                        ExecuteIf(ifCmd);
                        continue;

                    case ElseIfCommand elseIf:
                        ExecuteElseIf(elseIf);
                        continue;

                    case ElseCommand:
                        ExecuteElse();
                        continue;

                    case EndIfCommand:
                        if (branchTakenStack.Count > 0)
                            branchTakenStack.Pop();
                        currentIndex++;
                        continue;

                    case CallCommand call:
                        ExecuteCall(call);
                        continue;

                    case ReturnCommand:
                        ExecuteReturn();
                        continue;

                    // === Non-blocking: Other / 非阻塞：其他 ===
                    case VideoCommand video:
                        videoManager.PlayVideo(video.VideoName);
                        currentIndex++;
                        continue;

                    case NotifyCommand notify:
                        ExecuteNotify(notify);
                        currentIndex++;
                        continue;

                    default:
                        GD.PrintErr($"[ScriptPlayer] Unknown command: {command.GetType().Name}");
                        currentIndex++;
                        continue;
                }
            }
        }

        // ==================== Command executors / 命令执行器 ====================

        /// <summary>Execute dialogue: show text in dialogue box (blocking) / 执行对话（阻塞）</summary>
        private void ExecuteDialogue(DialogueCommand dialogue)
        {
            dialogueBox.ShowDialogue(dialogue.CharacterID, dialogue.Text);
            GD.Print($"[ScriptPlayer] Dialogue: {dialogue.CharacterID}: {dialogue.Text}");
        }

        /// <summary>Execute background change / 执行背景切换</summary>
        private void ExecuteBackground(BackgroundCommand background)
        {
            backgroundManager.SetBackground(background.BackgroundName);
        }

        /// <summary>Execute BGM playback / 执行BGM播放</summary>
        private void ExecuteBgm(BgmCommand bgm)
        {
            audioManager.PlayBgm(bgm.BgmName);
        }

        /// <summary>Execute CV playback / 执行CV播放</summary>
        private void ExecuteCV(CvCommand cv)
        {
            audioManager.PlayCV(cv.CvID);
        }

        /// <summary>Execute show character / 执行显示角色</summary>
        private void ExecuteShow(ShowCommand cmd)
        {
            if (characterManager == null)
            {
                GD.PrintErr("[ScriptPlayer] CharacterManager not set! Add a CharacterLayer node with CharacterManager script.");
                return;
            }
            characterManager.ShowCharacter(cmd.CharacterId, cmd.Expression, cmd.Position, cmd.FadeTime);
        }

        /// <summary>Execute expression change / 执行表情切换</summary>
        private void ExecuteExpression(ExpressionCommand cmd)
        {
            if (characterManager == null)
            {
                GD.PrintErr("[ScriptPlayer] CharacterManager not set!");
                return;
            }
            characterManager.ChangeExpression(cmd.CharacterId, cmd.Expression);
        }

        /// <summary>Execute hide character / 执行隐藏角色</summary>
        private void ExecuteHide(HideCommand cmd)
        {
            if (characterManager == null)
            {
                GD.PrintErr("[ScriptPlayer] CharacterManager not set!");
                return;
            }
            characterManager.HideCharacter(cmd.CharacterId, cmd.FadeTime);
        }

        /// <summary>Execute clear position / 执行清空位置</summary>
        private void ExecuteClear(ClearCommand cmd)
        {
            if (characterManager == null)
            {
                GD.PrintErr("[ScriptPlayer] CharacterManager not set!");
                return;
            }
            characterManager.ClearPosition(cmd.Position);
        }

        /// <summary>Execute jump to label / 执行跳转</summary>
        private void ExecuteJump(JumpCommand jump)
        {
            if (labelMap.TryGetValue(jump.TargetLabel, out int index))
            {
                currentIndex = index;
                GD.Print($"[ScriptPlayer] Jump -> {jump.TargetLabel}");
            }
            else
            {
                GD.PrintErr($"[ScriptPlayer] Label not found: {jump.TargetLabel}");
            }
        }

        /// <summary>Execute set variable / 执行设置变量</summary>
        private void ExecuteSet(SetCommand set)
        {
            variableManager.Set(set.Name, set.Value);
        }

        /// <summary>Execute timer command / 执行计时器命令</summary>
        private void ExecuteTime(TimeCommand cmd)
        {
            // Create timer with duration / 创建计时器
            if (cmd.Action == "create" && cmd.Time > 0)
            {
                timerManager.CreateTimer(cmd.TimerName, cmd.Time);
                return;
            }

            string action = cmd.Action.Trim();

            if (action == "start")
            {
                timerManager.Start(cmd.TimerName);
                return;
            }
            if (action == "stop")
            {
                timerManager.Stop(cmd.TimerName);
                return;
            }
            if (action == "hide")
            {
                timerManager.Hide(cmd.TimerName);
                return;
            }
            if (action == "show")
            {
                timerManager.Show(cmd.TimerName);
                return;
            }

            // +/-N: add/subtract time / 增加/减少时间
            if ((action.StartsWith("+") || action.StartsWith("-")) && float.TryParse(action, out float delta))
            {
                timerManager.AddTime(cmd.TimerName, delta);
                return;
            }

            GD.PrintErr($"[ScriptPlayer] Unknown @time action: {cmd.TimerName} {action}");
        }

        /// <summary>Execute fade effect / 执行淡入淡出</summary>
        private void ExecuteFade(FadeCommand cmd)
        {
            if (fadeController == null)
            {
                GD.PrintErr("[ScriptPlayer] FadeController not set! Add a FadeLayer node with FadeController script.");
                return;
            }

            if (cmd.Direction == "in")
                fadeController.FadeIn(cmd.Duration, cmd.GetColor());
            else
                fadeController.FadeOut(cmd.Duration);
        }

        /// <summary>Execute screen shake / 执行屏幕震动</summary>
        private void ExecuteShake(ShakeCommand cmd)
        {
            if (shakeController == null)
            {
                GD.PrintErr("[ScriptPlayer] ShakeController not set!");
                return;
            }
            shakeController.Shake(cmd.Duration, cmd.Intensity);
        }

        /// <summary>Execute wait (blocking) / 执行等待（阻塞）</summary>
        private void ExecuteWait(WaitCommand cmd)
        {
            isWaiting = true;
            waitRemaining = cmd.WaitTime;
            GD.Print($"[ScriptPlayer] Wait: {cmd.WaitTime}s");
        }

        /// <summary>Execute notification / 执行通知</summary>
        private void ExecuteNotify(NotifyCommand notify)
        {
            notificationManager.Show(notify.Text, notify.Type);
        }

        // ==================== Conditional branching / 条件分支 ====================

        private void ExecuteIf(IfCommand cmd)
        {
            bool result = EvaluateIf(cmd);
            GD.Print($"[ScriptPlayer] If: {cmd.VariableName} {cmd.Operator} {cmd.Value} -> {result}");

            branchTakenStack.Push(result);

            if (result)
            {
                currentIndex++;
                return;
            }

            BlockMatch block = FindBlock(currentIndex + 1);
            if (block.Type == BlockSearchResult.NotFound)
            {
                GD.PrintErr("[ScriptPlayer] @endif not found");
                return;
            }

            currentIndex = block.Type == BlockSearchResult.ElseIf ? block.Index : block.Index + 1;
        }

        private void ExecuteElseIf(ElseIfCommand cmd)
        {
            if (branchTakenStack.Peek())
            {
                currentIndex = FindEndIf(currentIndex + 1) + 1;
                return;
            }

            bool result = EvaluateIf(new IfCommand(cmd.VariableName, cmd.Operator, cmd.Value));
            GD.Print($"[ScriptPlayer] ElseIf: {cmd.VariableName} {cmd.Operator} {cmd.Value} -> {result}");

            if (result)
            {
                branchTakenStack.Pop();
                branchTakenStack.Push(true);
                currentIndex++;
                return;
            }

            BlockMatch block = FindBlock(currentIndex + 1);
            currentIndex = block.Type == BlockSearchResult.ElseIf ? block.Index : block.Index + 1;
        }

        private void ExecuteElse()
        {
            if (branchTakenStack.Peek())
            {
                currentIndex = FindEndIf(currentIndex + 1) + 1;
                return;
            }

            branchTakenStack.Pop();
            branchTakenStack.Push(true);
            currentIndex++;
        }

        /// <summary>
        /// Find next else-if, else, or end-if from the current position.
        /// 从当前位置查找最近的else-if、else或end-if。
        /// </summary>
        private BlockMatch FindBlock(int start)
        {
            int depth = 0;
            for (int i = start; i < commands.Count; i++)
            {
                switch (commands[i])
                {
                    case IfCommand:
                        depth++;
                        break;
                    case EndIfCommand:
                        if (depth == 0)
                            return new BlockMatch(BlockSearchResult.EndIf, i);
                        depth--;
                        break;
                    case ElseIfCommand:
                        if (depth == 0)
                            return new BlockMatch(BlockSearchResult.ElseIf, i);
                        break;
                    case ElseCommand:
                        if (depth == 0)
                            return new BlockMatch(BlockSearchResult.Else, i);
                        break;
                }
            }
            return new BlockMatch(BlockSearchResult.NotFound, -1);
        }

        private int FindEndIf(int start)
        {
            int depth = 0;
            for (int i = start; i < commands.Count; i++)
            {
                switch (commands[i])
                {
                    case IfCommand:
                        depth++;
                        break;
                    case EndIfCommand:
                        if (depth == 0)
                            return i;
                        depth--;
                        break;
                }
            }
            return -1;
        }

        private bool EvaluateIf(IfCommand cmd)
        {
            object left = variableManager.Get(cmd.VariableName);
            object right = cmd.Value;

            GD.Print($"[ScriptPlayer] Eval: {cmd.VariableName}={left} ({left?.GetType().Name}) {cmd.Operator} {right} ({right?.GetType().Name})");

            return cmd.Operator switch
            {
                "==" => Equals(left, right),
                "!=" => !Equals(left, right),
                ">" => System.Convert.ToSingle(left) > System.Convert.ToSingle(right),
                "<" => System.Convert.ToSingle(left) < System.Convert.ToSingle(right),
                ">=" => System.Convert.ToSingle(left) >= System.Convert.ToSingle(right),
                "<=" => System.Convert.ToSingle(left) <= System.Convert.ToSingle(right),
                _ => false
            };
        }

        // ==================== Subroutine: call/return / 子程序调用 ====================

        private void ExecuteCall(CallCommand call)
        {
            callStack.Push(currentIndex + 1);
            if (labelMap.TryGetValue(call.TargetLabel, out int index))
            {
                currentIndex = index;
                GD.Print($"[ScriptPlayer] Call -> {call.TargetLabel}");
            }
            else
            {
                GD.PrintErr($"[ScriptPlayer] Label not found: {call.TargetLabel}");
            }
        }

        private void ExecuteReturn()
        {
            if (callStack.Count == 0)
            {
                GD.PrintErr("[ScriptPlayer] @return without matching @call");
                return;
            }
            currentIndex = callStack.Pop();
            GD.Print($"[ScriptPlayer] Return -> {currentIndex}");
        }

        // ==================== Choice handling / 选项处理 ====================

        private void ExecuteChoice(ChoiceCommand choice)
        {
            currentChoice = choice;
            waitingChoice = true;
            choiceUI.ShowChoices(choice.Options);
        }

        /// <summary>Player clicked a choice option / 玩家点击了选项</summary>
        private void OnChoiceSelected(int index)
        {
            ChoiceOption option = currentChoice.Options[index];
            GD.Print($"[ScriptPlayer] Player chose: {option.Text} -> {option.Id}");

            if (!labelMap.TryGetValue(option.Id, out int target))
            {
                GD.PrintErr($"[ScriptPlayer] Label not found: {option.Id}");
                return;
            }

            waitingChoice = false;
            currentChoice = null;
            currentIndex = target;
            ExecuteCurrentCommand();
        }

        // ==================== Label map / 标签映射 ====================

        private void BuildLabelMap()
        {
            labelMap.Clear();
            for (int i = 0; i < commands.Count; i++)
            {
                if (commands[i] is LabelCommand label)
                {
                    if (labelMap.ContainsKey(label.LabelName))
                    {
                        GD.PrintErr($"[ScriptPlayer] Duplicate label: {label.LabelName}");
                        continue;
                    }
                    labelMap.Add(label.LabelName, i);
                    GD.Print($"[ScriptPlayer] Label: {label.LabelName} -> {i}");
                }
            }
        }

        // ==================== Process & Input / 帧更新与输入 ====================

        public override void _Process(double delta)
        {
            // Handle @wait / 处理等待
            if (isWaiting)
            {
                waitRemaining -= (float)delta;
                if (waitRemaining <= 0)
                {
                    isWaiting = false;
                    waitRemaining = 0;
                    currentIndex++;
                    ExecuteCurrentCommand();
                }
            }
        }

        /// <summary>Advance to the next command / 前进到下一条命令</summary>
        public void Next()
        {
            // Don't allow advancing during choice selection / 选择时禁止推进
            if (waitingChoice)
                return;

            if (currentIndex >= commands.Count - 1)
                return;

            currentIndex++;
            ExecuteCurrentCommand();
        }

        public override void _Input(InputEvent @event)
        {
            if (!@event.IsActionPressed("advance"))
                return;

            // Don't allow advancing during choice selection / 选择时禁止推进
            if (waitingChoice)
                return;

            if (dialogueBox.IsTyping)
            {
                dialogueBox.FinishTyping();
            }
            else
            {
                Next();
            }
        }
    }
}
