using System.Collections.Generic;
using Godot;
using NovelEngine.Commands;
using NovelEngine.Data;

namespace NovelEngine
{
    /// <summary>
    /// Parses .txt script files into a list of ScriptCommand objects.
    /// 将 .txt 剧本文件解析为 ScriptCommand 对象列表。
    /// Supports 30+ command types and multi-line @choice blocks.
    /// </summary>
    public class ScriptLoader
    {
        /// <summary>
        /// Load raw text from a script file.
        /// 从剧本文件加载原始文本。
        /// </summary>
        public string LoadText(string fileName)
        {
            string path = EngineConfig.ScriptDirectory + fileName;

            if (!FileAccess.FileExists(path))
            {
                GD.PrintErr($"[ScriptLoader] Script not found: {path}");
                return "";
            }

            using FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
            return file.GetAsText();
        }

        /// <summary>
        /// Load script text split into lines.
        /// 加载剧本文本并拆分为行。
        /// </summary>
        public string[] LoadLines(string fileName)
        {
            string text = LoadText(fileName);
            if (string.IsNullOrEmpty(text))
                return new string[0];

            text = text.Replace("\r", "");
            return text.Split('\n');
        }

        /// <summary>
        /// Load and parse a script file into command list.
        /// 加载并解析剧本文件为命令列表。
        /// </summary>
        public List<ScriptCommand> Load(string fileName)
        {
            List<ScriptCommand> commands = new();
            string[] lines = LoadLines(fileName);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // ========================
                // @choice multi-line block / 多行选择块
                // ========================
                if (line == "@choice")
                {
                    List<ChoiceOption> options = new();
                    i++;

                    while (i < lines.Length)
                    {
                        string optionLine = lines[i].Trim();
                        if (optionLine == "@endchoice")
                            break;

                        if (string.IsNullOrWhiteSpace(optionLine))
                        {
                            i++;
                            continue;
                        }

                        string[] parts = optionLine.Split('|', 2);
                        if (parts.Length != 2)
                        {
                            GD.PrintErr($"[ScriptLoader] Choice format error: {optionLine}");
                        }
                        else
                        {
                            options.Add(new ChoiceOption(parts[0].Trim(), parts[1].Trim()));
                        }
                        i++;
                    }

                    commands.Add(new ChoiceCommand(options.ToArray()));
                    continue;
                }

                // ========================
                // Single-line commands / 单行命令
                // ========================
                ScriptCommand command = ParseLine(line);
                if (command != null)
                    commands.Add(command);
            }

            GD.Print($"[ScriptLoader] Loaded {commands.Count} commands from {fileName}");
            return commands;
        }

        /// <summary>
        /// Parse a single line into a command object.
        /// 将单行文本解析为命令对象。
        /// </summary>
        private ScriptCommand ParseLine(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;
            if (line.StartsWith("#"))
                return null;

            // @bg background_name
            if (line.StartsWith("@bg "))
                return new BackgroundCommand(line.Substring(4).Trim());

            // @bgm track_name
            if (line.StartsWith("@bgm "))
                return new BgmCommand(line.Substring(5).Trim());

            // @cv voice_id
            if (line.StartsWith("@cv "))
                return new CvCommand(line.Substring(4).Trim());

            // @show character expression position [fadeTime]
            if (line.StartsWith("@show "))
            {
                string args = line.Substring(6).Trim();
                string[] parts = args.Split(' ', 4);
                if (parts.Length >= 3)
                {
                    float fade = 0f;
                    if (parts.Length >= 4)
                        float.TryParse(parts[3], out fade);
                    return new ShowCommand(parts[0], parts[1], parts[2], fade);
                }
                GD.PrintErr($"[ScriptLoader] Show format error: {line}");
                return null;
            }

            // @video name [wait]
            if (line.StartsWith("@video "))
            {
                string content = line.Substring(7).Trim();
                string[] parts = content.Split(' ', 2);
                bool wait = parts.Length > 1 && parts[1] == "wait";
                return new VideoCommand(parts[0], wait);
            }

            // @expression character expression
            if (line.StartsWith("@expression "))
            {
                string args = line.Substring(12).Trim();
                string[] parts = args.Split(' ', 2);
                if (parts.Length >= 2)
                    return new ExpressionCommand(parts[0], parts[1]);
                GD.PrintErr($"[ScriptLoader] Expression format error: {line}");
                return null;
            }

            // @hide character [fadeTime]
            if (line.StartsWith("@hide "))
            {
                string args = line.Substring(6).Trim();
                string[] parts = args.Split(' ', 2);
                float fade = 0f;
                if (parts.Length >= 2)
                    float.TryParse(parts[1], out fade);
                return new HideCommand(parts[0], fade);
            }

            // @clear position
            if (line.StartsWith("@clear "))
                return new ClearCommand(line.Substring(7).Trim());

            // @stopbgm
            if (line.StartsWith("@stopbgm"))
                return new StopBgmCommand();

            // @stopcv
            if (line.StartsWith("@stopcv"))
                return new StopCvCommand();

            // @volumebgm value
            if (line.StartsWith("@volumebgm "))
            {
                string value = line.Substring(11).Trim();
                if (float.TryParse(value, out float v))
                    return new VolumeBgmCommand(v);
                GD.PrintErr($"[ScriptLoader] VolumeBgm format error: {line}");
                return null;
            }

            // @volumecv value
            if (line.StartsWith("@volumecv "))
            {
                string value = line.Substring(10).Trim();
                if (float.TryParse(value, out float v))
                    return new VolumeCvCommand(v);
                GD.PrintErr($"[ScriptLoader] VolumeCv format error: {line}");
                return null;
            }

            // @label name
            if (line.StartsWith("@label "))
                return new LabelCommand(line.Substring(7).Trim());

            // @jump label
            if (line.StartsWith("@jump "))
                return new JumpCommand(line.Substring(6).Trim());

            // @notify type text
            if (line.StartsWith("@notify "))
            {
                string content = line.Substring(8).Trim();
                string[] parts = content.Split(' ', 2);
                if (parts.Length != 2)
                {
                    GD.PrintErr($"[ScriptLoader] Notify format error: {line}");
                    return null;
                }

                NotificationType type = parts[0].ToLower() switch
                {
                    "evidence" => NotificationType.Evidence,
                    "relationship" => NotificationType.Relationship,
                    "warning" => NotificationType.Warning,
                    "system" => NotificationType.System,
                    _ => NotificationType.Normal
                };
                return new NotifyCommand(type, parts[1]);
            }

            // @if variable op value
            if (line.StartsWith("@if "))
                return ParseConditional(line.Substring(4).Trim(), isElseIf: false);

            // @elseif variable op value
            if (line.StartsWith("@elseif "))
                return ParseConditional(line.Substring(8).Trim(), isElseIf: true);

            // @else
            if (line == "@else")
                return new ElseCommand();

            // @endif
            if (line.StartsWith("@endif"))
                return new EndIfCommand();

            // @call label
            if (line.StartsWith("@call "))
                return new CallCommand(line.Substring(6).Trim());

            // @return
            if (line == "@return")
                return new ReturnCommand();

            // @set variable=value
            if (line.StartsWith("@set "))
            {
                string content = line.Substring(5).Trim();
                string[] parts = content.Split('=', 2);
                if (parts.Length != 2)
                {
                    GD.PrintErr($"[ScriptLoader] Set format error: {line}");
                    return null;
                }
                return new SetCommand(parts[0].Trim(), ParseValue(parts[1].Trim()));
            }

            // @fadein duration [color]
            if (line.StartsWith("@fadein "))
            {
                string args = line.Substring(8).Trim();
                string[] parts = args.Split(' ', 2);
                if (parts.Length >= 1 && float.TryParse(parts[0], out float dur))
                {
                    string color = parts.Length >= 2 ? parts[1] : "black";
                    return new FadeCommand("in", dur, color);
                }
                GD.PrintErr($"[ScriptLoader] FadeIn format error: {line}");
                return null;
            }

            // @fadeout duration
            if (line.StartsWith("@fadeout "))
            {
                string value = line.Substring(9).Trim();
                if (float.TryParse(value, out float dur))
                    return new FadeCommand("out", dur);
                GD.PrintErr($"[ScriptLoader] FadeOut format error: {line}");
                return null;
            }

            // @shake duration intensity
            if (line.StartsWith("@shake "))
            {
                string args = line.Substring(7).Trim();
                string[] parts = args.Split(' ', 2);
                if (parts.Length >= 2 &&
                    float.TryParse(parts[0], out float dur) &&
                    float.TryParse(parts[1], out float intensity))
                    return new ShakeCommand(dur, intensity);
                GD.PrintErr($"[ScriptLoader] Shake format error: {line}");
                return null;
            }

            // @wait seconds
            if (line.StartsWith("@wait "))
            {
                string value = line.Substring(6).Trim();
                if (float.TryParse(value, out float sec))
                    return new WaitCommand(sec);
                GD.PrintErr($"[ScriptLoader] Wait format error: {line}");
                return null;
            }

            // @time name action [value]
            if (line.StartsWith("@time "))
            {
                string content = line.Substring(6).Trim();
                string[] parts = content.Split(' ', 2);
                if (parts.Length < 2)
                {
                    GD.PrintErr($"[ScriptLoader] Time format error: {line}");
                    return null;
                }

                string timerName = parts[0];
                string value = parts[1].Trim();

                // create with duration (plain number, not starting with +/-)
                if (!value.StartsWith("+") && !value.StartsWith("-") && float.TryParse(value, out float seconds))
                    return new TimeCommand(timerName, "create", seconds);

                // start, stop, hide, show, +/-N
                return new TimeCommand(timerName, value);
            }

            // ========================
            // Dialogue line: characterID: text / 对话行
            // ========================
            string[] dialogueParts = line.Split(':', 2);
            if (dialogueParts.Length != 2)
            {
                GD.PrintErr($"[ScriptLoader] Line format error: {line}");
                return null;
            }

            return new DialogueCommand(dialogueParts[0].Trim(), dialogueParts[1].Trim());
        }

        /// <summary>
        /// Parse an @if or @elseif condition line.
        /// 解析 @if 或 @elseif 条件行。
        /// </summary>
        private ScriptCommand ParseConditional(string content, bool isElseIf)
        {
            string[] operators = { "==", "!=", ">=", "<=", ">", "<" };

            foreach (string op in operators)
            {
                int index = content.IndexOf(op);
                if (index == -1)
                    continue;

                string varName = content.Substring(0, index).Trim();
                string valueText = content.Substring(index + op.Length).Trim();
                object value = ParseValue(valueText);

                return isElseIf
                    ? new ElseIfCommand(varName, op, value)
                    : new IfCommand(varName, op, value);
            }

            GD.PrintErr($"[ScriptLoader] Conditional format error: {content}");
            return null;
        }

        /// <summary>
        /// Auto-detect and parse a value (bool, int, float, string).
        /// 自动检测并解析值（布尔、整数、浮点、字符串）。
        /// </summary>
        private object ParseValue(string text)
        {
            if (bool.TryParse(text, out bool boolVal))
                return boolVal;
            if (int.TryParse(text, out int intVal))
                return intVal;
            if (float.TryParse(text, out float floatVal))
                return floatVal;
            return text;
        }
    }
}
