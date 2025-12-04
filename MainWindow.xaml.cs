using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using DesignPatternsDemo.Models;
using DesignPatternsDemo.Services;

namespace DesignPatternsDemo
{
    public class PatternItem
    {
        public string Name { get; set; } = string.Empty;
        public DesignPattern Pattern { get; set; } = null!;
    }

    public class CategoryItem
    {
        public string Key { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public partial class MainWindow : Window
    {
        private bool _isEnglish = false;
        private List<DesignPattern> _allPatterns;
        private DesignPatternService _patternService;

        public MainWindow()
        {
            InitializeComponent();
            _patternService = new DesignPatternService();
            _allPatterns = _patternService.GetAllPatterns();
            InitializeUI();
        }

        private void InitializeUI()
        {
            // 初始化分类下拉框
            CategoryComboBox.ItemsSource = new[]
            {
                new CategoryItem { Key = "All", Value = _isEnglish ? "All Categories" : "全部分类" },
                new CategoryItem { Key = "Creational", Value = _isEnglish ? "Creational Patterns" : "创建型模式" },
                new CategoryItem { Key = "Structural", Value = _isEnglish ? "Structural Patterns" : "结构型模式" },
                new CategoryItem { Key = "Behavioral", Value = _isEnglish ? "Behavioral Patterns" : "行为型模式" }
            };
            CategoryComboBox.DisplayMemberPath = "Value";
            CategoryComboBox.SelectedIndex = 0;

            // 加载模式列表
            LoadPatterns();
        }

        private void LoadPatterns()
        {
            string categoryKey = "All";
            if (CategoryComboBox.SelectedItem is CategoryItem selectedCategory)
            {
                categoryKey = selectedCategory.Key;
            }

            List<DesignPattern> filteredPatterns;
            if (categoryKey == "All")
            {
                filteredPatterns = _allPatterns;
            }
            else
            {
                var category = (PatternCategory)System.Enum.Parse(typeof(PatternCategory), categoryKey);
                filteredPatterns = _allPatterns.Where(p => p.Category == category).ToList();
            }

            var items = filteredPatterns.Select(p => new PatternItem
            {
                Name = _isEnglish ? p.NameEn : p.Name,
                Pattern = p
            }).ToList();
            
            PatternList.ItemsSource = items;
            
            // 自动选择第一个模式
            if (items.Count > 0)
            {
                DisplayPattern(items[0].Pattern);
            }
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadPatterns();
        }

        private void PatternButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.DataContext is PatternItem patternItem)
            {
                DisplayPattern(patternItem.Pattern);
            }
        }

        private void DisplayPattern(DesignPattern pattern)
        {
            // 显示模式名称
            PatternNameText.Text = _isEnglish ? pattern.NameEn : pattern.Name;

            // 显示分类
            string categoryText = pattern.Category switch
            {
                PatternCategory.Creational => _isEnglish ? "Creational Pattern" : "创建型模式",
                PatternCategory.Structural => _isEnglish ? "Structural Pattern" : "结构型模式",
                PatternCategory.Behavioral => _isEnglish ? "Behavioral Pattern" : "行为型模式",
                _ => ""
            };
            PatternCategoryText.Text = categoryText;

            // 显示描述
            DescriptionText.Text = _isEnglish ? pattern.DescriptionEn : pattern.Description;

            // 显示功能简介
            FunctionText.Text = _isEnglish ? pattern.FunctionEn : pattern.Function;

            // 显示生活举例
            LifeExampleText.Text = _isEnglish ? pattern.LifeExampleEn : pattern.LifeExample;

            // 显示代码示例
            var examples = _isEnglish ? pattern.ExamplesEn : pattern.Examples;
            if (examples.Count > 0)
            {
                Example1Text.Text = examples[0];
                Example1Text.Visibility = Visibility.Visible;
            }
            else
            {
                Example1Text.Visibility = Visibility.Collapsed;
            }

            if (examples.Count > 1)
            {
                Example2Text.Text = examples[1];
                Example2Text.Visibility = Visibility.Visible;
            }
            else
            {
                Example2Text.Visibility = Visibility.Collapsed;
            }

            if (examples.Count > 2)
            {
                Example3Text.Text = examples[2];
                Example3Text.Visibility = Visibility.Visible;
            }
            else
            {
                Example3Text.Visibility = Visibility.Collapsed;
            }
        }

        private void LanguageToggleBtn_Click(object sender, RoutedEventArgs e)
        {
            _isEnglish = !_isEnglish;
            LanguageToggleBtn.Content = _isEnglish ? "中文" : "English";
            
            // 重新加载UI
            InitializeUI();
            
            // 如果当前有选中的模式，重新显示
            if (PatternList.Items.Count > 0 && PatternList.Items[0] is PatternItem firstItem)
            {
                DisplayPattern(firstItem.Pattern);
            }
        }
    }
}

