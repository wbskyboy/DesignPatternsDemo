using System.Collections.Generic;

namespace DesignPatternsDemo.Models
{
    public class DesignPattern
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;
        public PatternCategory Category { get; set; }
        public string Description { get; set; } = string.Empty;
        public string DescriptionEn { get; set; } = string.Empty;
        public string Function { get; set; } = string.Empty;
        public string FunctionEn { get; set; } = string.Empty;
        public string LifeExample { get; set; } = string.Empty;
        public string LifeExampleEn { get; set; } = string.Empty;
        public List<string> Examples { get; set; }
        public List<string> ExamplesEn { get; set; }

        public DesignPattern()
        {
            Examples = new List<string>();
            ExamplesEn = new List<string>();
        }
    }

    public enum PatternCategory
    {
        Creational,    // 创建型
        Structural,    // 结构型
        Behavioral     // 行为型
    }
}

