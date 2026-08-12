using System.Collections.Generic;
using Godot;

namespace NovelEngine
{
    /// <summary>
    /// Stores and manages game variables for script flow control.
    /// 存储和管理游戏变量，用于脚本流程控制。
    /// Variables are set via @set command and evaluated in @if/@elseif conditions.
    /// </summary>
    public class VariableManager
    {
        /// <summary>Internal variable storage / 内部变量存储</summary>
        private readonly Dictionary<string, object> variables = new();

        /// <summary>
        /// Set a variable value. Creates if doesn't exist, updates if does.
        /// 设置变量值。不存在则创建，存在则更新。
        /// </summary>
        public void Set(string name, object value)
        {
            variables[name] = value;
            GD.Print($"[VariableManager] Set: {name} = {value}");
        }

        /// <summary>
        /// Get a variable value. Returns null if not found.
        /// 获取变量值。未找到返回null。
        /// </summary>
        public object Get(string name)
        {
            if (!variables.TryGetValue(name, out object value))
            {
                GD.PrintErr($"[VariableManager] Variable not found: {name}");
                return null;
            }
            return value;
        }

        /// <summary>
        /// Get a variable with type casting. Returns default(T) if not found.
        /// 获取变量的类型转换版本。未找到返回default(T)。
        /// </summary>
        public T Get<T>(string name)
        {
            object value = Get(name);
            if (value == null)
                return default;
            return (T)value;
        }

        /// <summary>
        /// Check if a variable exists.
        /// 检查变量是否存在。
        /// </summary>
        public bool Has(string name)
        {
            return variables.ContainsKey(name);
        }

        /// <summary>
        /// Remove a variable.
        /// 删除变量。
        /// </summary>
        public void Remove(string name)
        {
            variables.Remove(name);
        }

        /// <summary>
        /// Clear all variables.
        /// 清空所有变量。
        /// </summary>
        public void Clear()
        {
            variables.Clear();
        }

        /// <summary>
        /// Print all variables (debug).
        /// 打印所有变量（调试用）。
        /// </summary>
        public void PrintAll()
        {
            GD.Print("========== Variables ==========");
            foreach (var pair in variables)
            {
                GD.Print($"{pair.Key} = {pair.Value}");
            }
            GD.Print("===============================");
        }
    }
}
