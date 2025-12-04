using System;
using System.Collections.Generic;
using System.Linq;
using DesignPatternsDemo.Models;

namespace DesignPatternsDemo.Services
{
    public class DesignPatternService
    {
        public List<DesignPattern> GetAllPatterns()
        {
            var patterns = new List<DesignPattern>();

            // 创建型模式
            patterns.Add(CreateSingletonPattern());
            patterns.Add(CreateFactoryMethodPattern());
            patterns.Add(CreateAbstractFactoryPattern());
            patterns.Add(CreateBuilderPattern());
            patterns.Add(CreatePrototypePattern());

            // 结构型模式
            patterns.Add(CreateAdapterPattern());
            patterns.Add(CreateBridgePattern());
            patterns.Add(CreateCompositePattern());
            patterns.Add(CreateDecoratorPattern());
            patterns.Add(CreateFacadePattern());
            patterns.Add(CreateFlyweightPattern());
            patterns.Add(CreateProxyPattern());

            // 行为型模式
            patterns.Add(CreateChainOfResponsibilityPattern());
            patterns.Add(CreateCommandPattern());
            patterns.Add(CreateInterpreterPattern());
            patterns.Add(CreateIteratorPattern());
            patterns.Add(CreateMediatorPattern());
            patterns.Add(CreateMementoPattern());
            patterns.Add(CreateObserverPattern());
            patterns.Add(CreateStatePattern());
            patterns.Add(CreateStrategyPattern());
            patterns.Add(CreateTemplateMethodPattern());
            patterns.Add(CreateVisitorPattern());

            return patterns;
        }

        private DesignPattern CreateSingletonPattern()
        {
            return new DesignPattern
            {
                Id = "singleton",
                Name = "单例模式",
                NameEn = "Singleton Pattern",
                Category = PatternCategory.Creational,
                Description = "单例模式确保一个类只有一个实例，并提供一个全局访问点。这种模式常用于需要严格控制实例数量的场景，如配置管理、日志记录、数据库连接等。",
                DescriptionEn = "The Singleton pattern ensures that a class has only one instance and provides a global access point to it. This pattern is commonly used for scenarios requiring strict control over instance count, such as configuration management, logging, and database connections.",
                Function = "1. 确保类只有一个实例\n2. 提供全局访问点\n3. 延迟实例化（懒加载）\n4. 线程安全控制",
                FunctionEn = "1. Ensure a class has only one instance\n2. Provide a global access point\n3. Lazy initialization\n4. Thread-safe control",
                LifeExample = "生活中的单例模式就像公司的CEO，整个公司只有一个CEO，所有员工都通过同一个CEO来获取公司的决策和指导。无论何时需要CEO，都是同一个人，不会创建多个CEO。",
                LifeExampleEn = "In real life, the Singleton pattern is like a company's CEO - there's only one CEO in the entire company, and all employees access the same CEO for decisions and guidance. No matter when you need the CEO, it's always the same person, never multiple CEOs.",
                Examples = new List<string>
                {
                    @"// 示例1: 线程安全的单例模式（双重检查锁定）
public class DatabaseConnection
{
    private static DatabaseConnection? _instance;
    private static readonly object _lock = new object();
    private string _connectionString;
    private bool _isConnected;
    
    // 私有构造函数，防止外部实例化
    private DatabaseConnection()
    {
        _connectionString = ""Server=localhost;Database=MyDB;Integrated Security=true;"";
        _isConnected = false;
        Console.WriteLine(""数据库连接对象已创建"");
    }
    
    // 获取单例实例（双重检查锁定确保线程安全）
    public static DatabaseConnection GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new DatabaseConnection();
                }
            }
        }
        return _instance;
    }
    
    public void Connect()
    {
        if (!_isConnected)
        {
            Console.WriteLine($""正在连接到数据库: {_connectionString}"");
            _isConnected = true;
            Console.WriteLine(""数据库连接成功！"");
        }
        else
        {
            Console.WriteLine(""数据库已经连接"");
        }
    }
    
    public void Disconnect()
    {
        if (_isConnected)
        {
            Console.WriteLine(""断开数据库连接"");
            _isConnected = false;
        }
    }
    
    public void ExecuteQuery(string query)
    {
        if (!_isConnected)
        {
            Console.WriteLine(""错误: 数据库未连接"");
            return;
        }
        Console.WriteLine($""执行查询: {query}"");
    }
    
    public bool IsConnected => _isConnected;
}

// 使用示例
var db1 = DatabaseConnection.GetInstance();
var db2 = DatabaseConnection.GetInstance();
Console.WriteLine($""db1 == db2: {db1 == db2}""); // True，同一个实例

db1.Connect();
db2.ExecuteQuery(""SELECT * FROM Users""); // 使用同一个实例
db1.Disconnect();",

                    @"// 示例2: 使用Lazy<T>实现的单例模式（推荐方式）
public class Logger
{
    // Lazy<T> 提供线程安全的延迟初始化
    private static readonly Lazy<Logger> _instance = 
        new Lazy<Logger>(() => new Logger(), LazyThreadSafetyMode.ExecutionAndPublication);
    
    private readonly List<string> _logEntries;
    private readonly object _lockObject = new object();
    
    // 私有构造函数
    private Logger()
    {
        _logEntries = new List<string>();
        Console.WriteLine(""日志记录器已初始化"");
    }
    
    // 单例访问点
    public static Logger Instance => _instance.Value;
    
    // 记录日志
    public void Log(string message, LogLevel level = LogLevel.Info)
    {
        var logEntry = $""[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}"";
        
        lock (_lockObject)
        {
            _logEntries.Add(logEntry);
            Console.WriteLine(logEntry);
        }
    }
    
    // 获取所有日志
    public List<string> GetAllLogs()
    {
        lock (_lockObject)
        {
            return new List<string>(_logEntries);
        }
    }
    
    // 清空日志
    public void ClearLogs()
    {
        lock (_lockObject)
        {
            _logEntries.Clear();
            Console.WriteLine(""日志已清空"");
        }
    }
    
    public int LogCount => _logEntries.Count;
}

public enum LogLevel
{
    Debug,
    Info,
    Warning,
    Error
}

// 使用示例
Logger.Instance.Log(""应用程序启动"", LogLevel.Info);
Logger.Instance.Log(""用户登录成功"", LogLevel.Info);
Logger.Instance.Log(""数据库连接失败"", LogLevel.Error);
Logger.Instance.Log(""内存使用率过高"", LogLevel.Warning);

Console.WriteLine($""总日志数: {Logger.Instance.LogCount}"");",

                    @"// 示例3: 配置管理器的单例模式（带加载和保存功能）
public class ConfigurationManager
{
    private static ConfigurationManager? _instance;
    private static readonly object _lock = new object();
    private readonly Dictionary<string, string> _config;
    private readonly string _configFilePath;
    
    private ConfigurationManager()
    {
        _configFilePath = ""app.config"";
        _config = new Dictionary<string, string>();
        LoadConfiguration();
    }
    
    public static ConfigurationManager Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ConfigurationManager();
                    }
                }
            }
            return _instance;
        }
    }
    
    // 加载配置
    private void LoadConfiguration()
    {
        _config[""AppName""] = ""MyApp"";
        _config[""Version""] = ""1.0.0"";
        _config[""DatabaseConnectionString""] = ""Server=localhost;Database=MyDB;"";
        _config[""MaxConnections""] = ""100"";
        _config[""Timeout""] = ""30"";
        Console.WriteLine(""配置已加载"");
    }
    
    // 获取配置值
    public string GetValue(string key)
    {
        return _config.TryGetValue(key, out var value) ? value : string.Empty;
    }
    
    // 设置配置值
    public void SetValue(string key, string value)
    {
        _config[key] = value;
        Console.WriteLine($""配置已更新: {key} = {value}"");
    }
    
    // 获取所有配置
    public Dictionary<string, string> GetAllConfig()
    {
        return new Dictionary<string, string>(_config);
    }
    
    // 检查配置是否存在
    public bool ContainsKey(string key)
    {
        return _config.ContainsKey(key);
    }
    
    // 保存配置到文件（示例）
    public void SaveConfiguration()
    {
        Console.WriteLine($""配置已保存到: {_configFilePath}"");
        foreach (var kvp in _config)
        {
            Console.WriteLine($""  {kvp.Key} = {kvp.Value}"");
        }
    }
}

// 使用示例
var config = ConfigurationManager.Instance;
Console.WriteLine($""应用名称: {config.GetValue(""AppName"")}"");
Console.WriteLine($""版本: {config.GetValue(""Version"")}"");
Console.WriteLine($""数据库连接: {config.GetValue(""DatabaseConnectionString"")}"");

config.SetValue(""MaxConnections"", ""200"");
config.SetValue(""DebugMode"", ""true"");
config.SaveConfiguration();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Thread-safe Singleton (Double-Check Locking)
public class DatabaseConnection
{
    private static DatabaseConnection? _instance;
    private static readonly object _lock = new object();
    private string _connectionString;
    private bool _isConnected;
    
    // Private constructor to prevent external instantiation
    private DatabaseConnection()
    {
        _connectionString = ""Server=localhost;Database=MyDB;Integrated Security=true;"";
        _isConnected = false;
        Console.WriteLine(""Database connection object created"");
    }
    
    // Get singleton instance (double-check locking for thread safety)
    public static DatabaseConnection GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new DatabaseConnection();
                }
            }
        }
        return _instance;
    }
    
    public void Connect()
    {
        if (!_isConnected)
        {
            Console.WriteLine($""Connecting to database: {_connectionString}"");
            _isConnected = true;
            Console.WriteLine(""Database connected successfully!"");
        }
        else
        {
            Console.WriteLine(""Database already connected"");
        }
    }
    
    public void Disconnect()
    {
        if (_isConnected)
        {
            Console.WriteLine(""Disconnecting from database"");
            _isConnected = false;
        }
    }
    
    public void ExecuteQuery(string query)
    {
        if (!_isConnected)
        {
            Console.WriteLine(""Error: Database not connected"");
            return;
        }
        Console.WriteLine($""Executing query: {query}"");
    }
    
    public bool IsConnected => _isConnected;
}

// Usage
var db1 = DatabaseConnection.GetInstance();
var db2 = DatabaseConnection.GetInstance();
Console.WriteLine($""db1 == db2: {db1 == db2}""); // True, same instance

db1.Connect();
db2.ExecuteQuery(""SELECT * FROM Users""); // Using the same instance
db1.Disconnect();",

                    @"// Example 2: Singleton using Lazy<T> (Recommended approach)
public class Logger
{
    // Lazy<T> provides thread-safe lazy initialization
    private static readonly Lazy<Logger> _instance = 
        new Lazy<Logger>(() => new Logger(), LazyThreadSafetyMode.ExecutionAndPublication);
    
    private readonly List<string> _logEntries;
    private readonly object _lockObject = new object();
    
    // Private constructor
    private Logger()
    {
        _logEntries = new List<string>();
        Console.WriteLine(""Logger initialized"");
    }
    
    // Singleton access point
    public static Logger Instance => _instance.Value;
    
    // Log message
    public void Log(string message, LogLevel level = LogLevel.Info)
    {
        var logEntry = $""[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}"";
        
        lock (_lockObject)
        {
            _logEntries.Add(logEntry);
            Console.WriteLine(logEntry);
        }
    }
    
    // Get all logs
    public List<string> GetAllLogs()
    {
        lock (_lockObject)
        {
            return new List<string>(_logEntries);
        }
    }
    
    // Clear logs
    public void ClearLogs()
    {
        lock (_lockObject)
        {
            _logEntries.Clear();
            Console.WriteLine(""Logs cleared"");
        }
    }
    
    public int LogCount => _logEntries.Count;
}

public enum LogLevel
{
    Debug,
    Info,
    Warning,
    Error
}

// Usage
Logger.Instance.Log(""Application Started"", LogLevel.Info);
Logger.Instance.Log(""User logged in successfully"", LogLevel.Info);
Logger.Instance.Log(""Database connection failed"", LogLevel.Error);
Logger.Instance.Log(""High memory usage detected"", LogLevel.Warning);

Console.WriteLine($""Total logs: {Logger.Instance.LogCount}"");",

                    @"// Example 3: Configuration Manager Singleton (with load and save)
public class ConfigurationManager
{
    private static ConfigurationManager? _instance;
    private static readonly object _lock = new object();
    private readonly Dictionary<string, string> _config;
    private readonly string _configFilePath;
    
    private ConfigurationManager()
    {
        _configFilePath = ""app.config"";
        _config = new Dictionary<string, string>();
        LoadConfiguration();
    }
    
    public static ConfigurationManager Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new ConfigurationManager();
                    }
                }
            }
            return _instance;
        }
    }
    
    // Load configuration
    private void LoadConfiguration()
    {
        _config[""AppName""] = ""MyApp"";
        _config[""Version""] = ""1.0.0"";
        _config[""DatabaseConnectionString""] = ""Server=localhost;Database=MyDB;"";
        _config[""MaxConnections""] = ""100"";
        _config[""Timeout""] = ""30"";
        Console.WriteLine(""Configuration loaded"");
    }
    
    // Get configuration value
    public string GetValue(string key)
    {
        return _config.TryGetValue(key, out var value) ? value : string.Empty;
    }
    
    // Set configuration value
    public void SetValue(string key, string value)
    {
        _config[key] = value;
        Console.WriteLine($""Configuration updated: {key} = {value}"");
    }
    
    // Get all configurations
    public Dictionary<string, string> GetAllConfig()
    {
        return new Dictionary<string, string>(_config);
    }
    
    // Check if configuration exists
    public bool ContainsKey(string key)
    {
        return _config.ContainsKey(key);
    }
    
    // Save configuration to file (example)
    public void SaveConfiguration()
    {
        Console.WriteLine($""Configuration saved to: {_configFilePath}"");
        foreach (var kvp in _config)
        {
            Console.WriteLine($""  {kvp.Key} = {kvp.Value}"");
        }
    }
}

// Usage
var config = ConfigurationManager.Instance;
Console.WriteLine($""App Name: {config.GetValue(""AppName"")}"");
Console.WriteLine($""Version: {config.GetValue(""Version"")}"");
Console.WriteLine($""Database: {config.GetValue(""DatabaseConnectionString"")}"");

config.SetValue(""MaxConnections"", ""200"");
config.SetValue(""DebugMode"", ""true"");
config.SaveConfiguration();"
                }
            };
        }

        private DesignPattern CreateFactoryMethodPattern()
        {
            return new DesignPattern
            {
                Id = "factory-method",
                Name = "工厂方法模式",
                NameEn = "Factory Method Pattern",
                Category = PatternCategory.Creational,
                Description = "工厂方法模式定义了一个创建对象的接口，但让子类决定实例化哪一个类。工厂方法让类的实例化推迟到子类中进行。这种模式将对象的创建和使用分离，提高了代码的灵活性和可维护性。",
                DescriptionEn = "The Factory Method pattern defines an interface for creating objects, but lets subclasses decide which class to instantiate. Factory Method lets a class defer instantiation to subclasses. This pattern separates object creation from usage, improving code flexibility and maintainability.",
                Function = "1. 解耦对象的创建和使用\n2. 支持扩展新的产品类型\n3. 遵循开闭原则\n4. 集中管理对象创建逻辑",
                FunctionEn = "1. Decouple object creation from usage\n2. Support extending new product types\n3. Follow Open-Closed Principle\n4. Centralize object creation logic",
                LifeExample = "就像不同的餐厅有不同的厨师（工厂），中餐厅的厨师会做中餐，西餐厅的厨师会做西餐。虽然都是厨师（工厂接口），但每个餐厅（子类）决定做什么样的菜（产品）。",
                LifeExampleEn = "Like different restaurants have different chefs (factories) - a Chinese restaurant chef makes Chinese food, while a Western restaurant chef makes Western food. Although they're all chefs (factory interface), each restaurant (subclass) decides what kind of food (product) to make.",
                Examples = new List<string>
                {
                    @"// 示例1: 文档编辑器工厂
public abstract class Document
{
    public string FileName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    
    public abstract void Open();
    public abstract void Save();
    public abstract string GetDocumentType();
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($""文档类型: {GetDocumentType()}"");
        Console.WriteLine($""文件名: {FileName}"");
        Console.WriteLine($""创建时间: {CreatedDate}"");
        Console.WriteLine($""内容长度: {Content.Length} 字符"");
    }
}

public class WordDocument : Document
{
    public WordDocument()
    {
        CreatedDate = DateTime.Now;
    }
    
    public override void Open()
    {
        Console.WriteLine($""正在打开Word文档: {FileName}"");
        Console.WriteLine($""内容预览: {Content.Substring(0, Math.Min(50, Content.Length))}..."");
    }
    
    public override void Save()
    {
        Console.WriteLine($""正在保存Word文档: {FileName}"");
        Console.WriteLine($""已保存 {Content.Length} 字符到 .docx 文件"");
    }
    
    public override string GetDocumentType() => ""Word文档"";
}

public class PdfDocument : Document
{
    public PdfDocument()
    {
        CreatedDate = DateTime.Now;
    }
    
    public override void Open()
    {
        Console.WriteLine($""正在打开PDF文档: {FileName}"");
        Console.WriteLine($""PDF页数: {Content.Length / 1000 + 1}"");
    }
    
    public override void Save()
    {
        Console.WriteLine($""正在保存PDF文档: {FileName}"");
        Console.WriteLine($""已保存为PDF格式，大小: {Content.Length} 字节"");
    }
    
    public override string GetDocumentType() => ""PDF文档"";
}

public class ExcelDocument : Document
{
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    
    public ExcelDocument()
    {
        CreatedDate = DateTime.Now;
        RowCount = 100;
        ColumnCount = 10;
    }
    
    public override void Open()
    {
        Console.WriteLine($""正在打开Excel文档: {FileName}"");
        Console.WriteLine($""工作表: {RowCount} 行 x {ColumnCount} 列"");
    }
    
    public override void Save()
    {
        Console.WriteLine($""正在保存Excel文档: {FileName}"");
        Console.WriteLine($""已保存为 .xlsx 格式"");
    }
    
    public override string GetDocumentType() => ""Excel文档"";
}

public abstract class DocumentFactory
{
    public abstract Document CreateDocument();
    
    public void ProcessDocument(string fileName, string content)
    {
        var doc = CreateDocument();
        doc.FileName = fileName;
        doc.Content = content;
        
        Console.WriteLine(""=== 处理文档 === "");
        doc.DisplayInfo();
        doc.Open();
        doc.Save();
        Console.WriteLine(""================"");
    }
}

public class WordFactory : DocumentFactory
{
    public override Document CreateDocument() => new WordDocument();
}

public class PdfFactory : DocumentFactory
{
    public override Document CreateDocument() => new PdfDocument();
}

public class ExcelFactory : DocumentFactory
{
    public override Document CreateDocument() => new ExcelDocument();
}

// 使用示例
var wordFactory = new WordFactory();
wordFactory.ProcessDocument(""报告.docx"", ""这是一份重要的报告内容..."");

var pdfFactory = new PdfFactory();
pdfFactory.ProcessDocument(""文档.pdf"", ""PDF文档内容..."");

var excelFactory = new ExcelFactory();
excelFactory.ProcessDocument(""数据.xlsx"", ""Excel表格数据..."");",

                    @"// 示例2: 支付方式工厂
public interface IPayment
{
    void ProcessPayment(decimal amount);
    bool ValidatePayment(decimal amount);
}

public class CreditCardPayment : IPayment
{
    public void ProcessPayment(decimal amount) => 
        Console.WriteLine($""信用卡支付: {amount}元"");
    
    public bool ValidatePayment(decimal amount)
    {
        Console.WriteLine($""验证信用卡支付: {amount}元"");
        return amount > 0 && amount <= 10000;
    }
}

public class AlipayPayment : IPayment
{
    public void ProcessPayment(decimal amount) => 
        Console.WriteLine($""支付宝支付: {amount}元"");
    
    public bool ValidatePayment(decimal amount)
    {
        Console.WriteLine($""验证支付宝支付: {amount}元"");
        return amount > 0;
    }
}

public class WeChatPayment : IPayment
{
    public void ProcessPayment(decimal amount) => 
        Console.WriteLine($""微信支付: {amount}元"");
    
    public bool ValidatePayment(decimal amount)
    {
        Console.WriteLine($""验证微信支付: {amount}元"");
        return amount > 0 && amount <= 50000;
    }
}

public abstract class PaymentFactory
{
    public abstract IPayment CreatePayment();
    
    public void ProcessOrder(decimal amount)
    {
        var payment = CreatePayment();
        if (payment.ValidatePayment(amount))
        {
            payment.ProcessPayment(amount);
            Console.WriteLine(""支付成功！"");
        }
        else
        {
            Console.WriteLine(""支付验证失败！"");
        }
    }
}

public class CreditCardFactory : PaymentFactory
{
    public override IPayment CreatePayment() => new CreditCardPayment();
}

public class AlipayFactory : PaymentFactory
{
    public override IPayment CreatePayment() => new AlipayPayment();
}

public class WeChatFactory : PaymentFactory
{
    public override IPayment CreatePayment() => new WeChatPayment();
}

// 使用
var alipayFactory = new AlipayFactory();
alipayFactory.ProcessOrder(100);

var wechatFactory = new WeChatFactory();
wechatFactory.ProcessOrder(200);",

                    @"// 示例3: 数据库连接工厂
public interface IDatabaseConnection
{
    void Connect();
    void Disconnect();
    void ExecuteQuery(string query);
    bool IsConnected { get; }
}

public class SqlServerConnection : IDatabaseConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""正在连接到SQL Server..."");
        IsConnected = true;
        Console.WriteLine(""SQL Server连接成功！"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""断开SQL Server连接"");
        IsConnected = false;
    }
    
    public void ExecuteQuery(string query)
    {
        if (!IsConnected)
        {
            Console.WriteLine(""错误: 数据库未连接"");
            return;
        }
        Console.WriteLine($""执行SQL查询: {query}"");
    }
}

public class MySqlConnection : IDatabaseConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""正在连接到MySQL..."");
        IsConnected = true;
        Console.WriteLine(""MySQL连接成功！"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""断开MySQL连接"");
        IsConnected = false;
    }
    
    public void ExecuteQuery(string query)
    {
        if (!IsConnected)
        {
            Console.WriteLine(""错误: 数据库未连接"");
            return;
        }
        Console.WriteLine($""执行MySQL查询: {query}"");
    }
}

public class PostgreSQLConnection : IDatabaseConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""正在连接到PostgreSQL..."");
        IsConnected = true;
        Console.WriteLine(""PostgreSQL连接成功！"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""断开PostgreSQL连接"");
        IsConnected = false;
    }
    
    public void ExecuteQuery(string query)
    {
        if (!IsConnected)
        {
            Console.WriteLine(""错误: 数据库未连接"");
            return;
        }
        Console.WriteLine($""执行PostgreSQL查询: {query}"");
    }
}

public abstract class DatabaseFactory
{
    public abstract IDatabaseConnection CreateConnection();
    
    public void ExecuteDatabaseOperation(string query)
    {
        var connection = CreateConnection();
        connection.Connect();
        connection.ExecuteQuery(query);
        connection.Disconnect();
    }
}

public class SqlServerFactory : DatabaseFactory
{
    public override IDatabaseConnection CreateConnection() => 
        new SqlServerConnection();
}

public class MySqlFactory : DatabaseFactory
{
    public override IDatabaseConnection CreateConnection() => 
        new MySqlConnection();
}

public class PostgreSQLFactory : DatabaseFactory
{
    public override IDatabaseConnection CreateConnection() => 
        new PostgreSQLConnection();
}

// 使用
var sqlFactory = new SqlServerFactory();
sqlFactory.ExecuteDatabaseOperation(""SELECT * FROM Users"");

var mysqlFactory = new MySqlFactory();
mysqlFactory.ExecuteDatabaseOperation(""SELECT * FROM Products"");"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Document Editor Factory
public abstract class Document
{
    public string FileName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    
    public abstract void Open();
    public abstract void Save();
    public abstract string GetDocumentType();
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($""Document Type: {GetDocumentType()}"");
        Console.WriteLine($""File Name: {FileName}"");
        Console.WriteLine($""Created Date: {CreatedDate}"");
        Console.WriteLine($""Content Length: {Content.Length} characters"");
    }
}

public class WordDocument : Document
{
    public WordDocument()
    {
        CreatedDate = DateTime.Now;
    }
    
    public override void Open()
    {
        Console.WriteLine($""Opening Word Document: {FileName}"");
        Console.WriteLine($""Content Preview: {Content.Substring(0, Math.Min(50, Content.Length))}..."");
    }
    
    public override void Save()
    {
        Console.WriteLine($""Saving Word Document: {FileName}"");
        Console.WriteLine($""Saved {Content.Length} characters to .docx file"");
    }
    
    public override string GetDocumentType() => ""Word Document"";
}

public class PdfDocument : Document
{
    public PdfDocument()
    {
        CreatedDate = DateTime.Now;
    }
    
    public override void Open()
    {
        Console.WriteLine($""Opening PDF Document: {FileName}"");
        Console.WriteLine($""PDF Pages: {Content.Length / 1000 + 1}"");
    }
    
    public override void Save()
    {
        Console.WriteLine($""Saving PDF Document: {FileName}"");
        Console.WriteLine($""Saved as PDF format, size: {Content.Length} bytes"");
    }
    
    public override string GetDocumentType() => ""PDF Document"";
}

public class ExcelDocument : Document
{
    public int RowCount { get; set; }
    public int ColumnCount { get; set; }
    
    public ExcelDocument()
    {
        CreatedDate = DateTime.Now;
        RowCount = 100;
        ColumnCount = 10;
    }
    
    public override void Open()
    {
        Console.WriteLine($""Opening Excel Document: {FileName}"");
        Console.WriteLine($""Worksheet: {RowCount} rows x {ColumnCount} columns"");
    }
    
    public override void Save()
    {
        Console.WriteLine($""Saving Excel Document: {FileName}"");
        Console.WriteLine($""Saved as .xlsx format"");
    }
    
    public override string GetDocumentType() => ""Excel Document"";
}

public abstract class DocumentFactory
{
    public abstract Document CreateDocument();
    
    public void ProcessDocument(string fileName, string content)
    {
        var doc = CreateDocument();
        doc.FileName = fileName;
        doc.Content = content;
        
        Console.WriteLine(""=== Processing Document ==="");
        doc.DisplayInfo();
        doc.Open();
        doc.Save();
        Console.WriteLine(""=========================== "");
    }
}

public class WordFactory : DocumentFactory
{
    public override Document CreateDocument() => new WordDocument();
}

public class PdfFactory : DocumentFactory
{
    public override Document CreateDocument() => new PdfDocument();
}

public class ExcelFactory : DocumentFactory
{
    public override Document CreateDocument() => new ExcelDocument();
}

// Usage
var wordFactory = new WordFactory();
wordFactory.ProcessDocument(""Report.docx"", ""This is an important report content..."");

var pdfFactory = new PdfFactory();
pdfFactory.ProcessDocument(""Document.pdf"", ""PDF document content..."");

var excelFactory = new ExcelFactory();
excelFactory.ProcessDocument(""Data.xlsx"", ""Excel spreadsheet data..."");",

                    @"// Example 2: Payment Method Factory
public interface IPayment
{
    void ProcessPayment(decimal amount);
    bool ValidatePayment(decimal amount);
}

public class CreditCardPayment : IPayment
{
    public void ProcessPayment(decimal amount) => 
        Console.WriteLine($""Credit Card Payment: ${amount}"");
    
    public bool ValidatePayment(decimal amount)
    {
        Console.WriteLine($""Validating Credit Card Payment: ${amount}"");
        return amount > 0 && amount <= 10000;
    }
}

public class PayPalPayment : IPayment
{
    public void ProcessPayment(decimal amount) => 
        Console.WriteLine($""PayPal Payment: ${amount}"");
    
    public bool ValidatePayment(decimal amount)
    {
        Console.WriteLine($""Validating PayPal Payment: ${amount}"");
        return amount > 0;
    }
}

public class StripePayment : IPayment
{
    public void ProcessPayment(decimal amount) => 
        Console.WriteLine($""Stripe Payment: ${amount}"");
    
    public bool ValidatePayment(decimal amount)
    {
        Console.WriteLine($""Validating Stripe Payment: ${amount}"");
        return amount > 0 && amount <= 50000;
    }
}

public abstract class PaymentFactory
{
    public abstract IPayment CreatePayment();
    
    public void ProcessOrder(decimal amount)
    {
        var payment = CreatePayment();
        if (payment.ValidatePayment(amount))
        {
            payment.ProcessPayment(amount);
            Console.WriteLine(""Payment successful!"");
        }
        else
        {
            Console.WriteLine(""Payment validation failed!"");
        }
    }
}

public class CreditCardFactory : PaymentFactory
{
    public override IPayment CreatePayment() => new CreditCardPayment();
}

public class PayPalFactory : PaymentFactory
{
    public override IPayment CreatePayment() => new PayPalPayment();
}

public class StripeFactory : PaymentFactory
{
    public override IPayment CreatePayment() => new StripePayment();
}

// Usage
var paypalFactory = new PayPalFactory();
paypalFactory.ProcessOrder(100);

var stripeFactory = new StripeFactory();
stripeFactory.ProcessOrder(200);",

                    @"// Example 3: Database Connection Factory
public interface IDatabaseConnection
{
    void Connect();
    void Disconnect();
    void ExecuteQuery(string query);
    bool IsConnected { get; }
}

public class SqlServerConnection : IDatabaseConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""Connecting to SQL Server..."");
        IsConnected = true;
        Console.WriteLine(""SQL Server connected successfully!"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""Disconnecting from SQL Server"");
        IsConnected = false;
    }
    
    public void ExecuteQuery(string query)
    {
        if (!IsConnected)
        {
            Console.WriteLine(""Error: Database not connected"");
            return;
        }
        Console.WriteLine($""Executing SQL Query: {query}"");
    }
}

public class MySqlConnection : IDatabaseConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""Connecting to MySQL..."");
        IsConnected = true;
        Console.WriteLine(""MySQL connected successfully!"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""Disconnecting from MySQL"");
        IsConnected = false;
    }
    
    public void ExecuteQuery(string query)
    {
        if (!IsConnected)
        {
            Console.WriteLine(""Error: Database not connected"");
            return;
        }
        Console.WriteLine($""Executing MySQL Query: {query}"");
    }
}

public class PostgreSQLConnection : IDatabaseConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""Connecting to PostgreSQL..."");
        IsConnected = true;
        Console.WriteLine(""PostgreSQL connected successfully!"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""Disconnecting from PostgreSQL"");
        IsConnected = false;
    }
    
    public void ExecuteQuery(string query)
    {
        if (!IsConnected)
        {
            Console.WriteLine(""Error: Database not connected"");
            return;
        }
        Console.WriteLine($""Executing PostgreSQL Query: {query}"");
    }
}

public abstract class DatabaseFactory
{
    public abstract IDatabaseConnection CreateConnection();
    
    public void ExecuteDatabaseOperation(string query)
    {
        var connection = CreateConnection();
        connection.Connect();
        connection.ExecuteQuery(query);
        connection.Disconnect();
    }
}

public class SqlServerFactory : DatabaseFactory
{
    public override IDatabaseConnection CreateConnection() => 
        new SqlServerConnection();
}

public class MySqlFactory : DatabaseFactory
{
    public override IDatabaseConnection CreateConnection() => 
        new MySqlConnection();
}

public class PostgreSQLFactory : DatabaseFactory
{
    public override IDatabaseConnection CreateConnection() => 
        new PostgreSQLConnection();
}

// Usage
var sqlFactory = new SqlServerFactory();
sqlFactory.ExecuteDatabaseOperation(""SELECT * FROM Users"");

var mysqlFactory = new MySqlFactory();
mysqlFactory.ExecuteDatabaseOperation(""SELECT * FROM Products"");"
                }
            };
        }

        private DesignPattern CreateAbstractFactoryPattern()
        {
            return new DesignPattern
            {
                Id = "abstract-factory",
                Name = "抽象工厂模式",
                NameEn = "Abstract Factory Pattern",
                Category = PatternCategory.Creational,
                Description = "抽象工厂模式提供一个接口，用于创建相关或依赖对象的家族，而不需要明确指定具体类。它允许客户端使用抽象接口来创建一组相关对象，而无需关心具体的实现。",
                DescriptionEn = "The Abstract Factory pattern provides an interface for creating families of related or dependent objects without specifying their concrete classes. It allows clients to use an abstract interface to create a group of related objects without caring about their concrete implementations.",
                Function = "1. 创建相关对象的家族\n2. 确保产品之间的兼容性\n3. 隐藏具体类的实现\n4. 支持产品族的扩展",
                FunctionEn = "1. Create families of related objects\n2. Ensure compatibility between products\n3. Hide concrete class implementations\n4. Support product family extension",
                LifeExample = "就像家具工厂，现代风格工厂生产现代风格的椅子、桌子、沙发；古典风格工厂生产古典风格的椅子、桌子、沙发。客户只需要选择风格，就能得到一套风格统一、相互匹配的家具。",
                LifeExampleEn = "Like a furniture factory - a modern style factory produces modern chairs, tables, and sofas; a classical style factory produces classical chairs, tables, and sofas. Customers just need to choose a style to get a complete set of matching furniture.",
                Examples = new List<string>
                {
                    @"// 示例1: UI组件工厂（跨平台UI组件）
public interface IButton 
{ 
    void Render();
    void Click();
    string GetStyle();
}

public interface ITextBox 
{ 
    void Render();
    void SetText(string text);
    string GetText();
}

// Windows平台组件
public class WindowsButton : IButton
{
    public void Render() => Console.WriteLine(""渲染Windows风格按钮（扁平化设计）"");
    
    public void Click()
    {
        Console.WriteLine(""Windows按钮被点击"");
    }
    
    public string GetStyle() => ""Windows Fluent Design"";
}

public class WindowsTextBox : ITextBox
{
    private string _text = string.Empty;
    
    public void Render() => Console.WriteLine(""渲染Windows风格文本框（圆角边框）"");
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""Windows文本框内容已设置: {text}"");
    }
    
    public string GetText() => _text;
}

// Mac平台组件
public class MacButton : IButton
{
    public void Render() => Console.WriteLine(""渲染Mac风格按钮（圆角设计）"");
    
    public void Click()
    {
        Console.WriteLine(""Mac按钮被点击"");
    }
    
    public string GetStyle() => ""macOS Big Sur Style"";
}

public class MacTextBox : ITextBox
{
    private string _text = string.Empty;
    
    public void Render() => Console.WriteLine(""渲染Mac风格文本框（毛玻璃效果）"");
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""Mac文本框内容已设置: {text}"");
    }
    
    public string GetText() => _text;
}

// Linux平台组件
public class LinuxButton : IButton
{
    public void Render() => Console.WriteLine(""渲染Linux风格按钮（GTK主题）"");
    
    public void Click()
    {
        Console.WriteLine(""Linux按钮被点击"");
    }
    
    public string GetStyle() => ""GTK Theme"";
}

public class LinuxTextBox : ITextBox
{
    private string _text = string.Empty;
    
    public void Render() => Console.WriteLine(""渲染Linux风格文本框（简洁设计）"");
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""Linux文本框内容已设置: {text}"");
    }
    
    public string GetText() => _text;
}

// 抽象工厂接口
public interface IUIFactory
{
    IButton CreateButton();
    ITextBox CreateTextBox();
    
    // 创建完整的UI界面
    void CreateUI()
    {
        var button = CreateButton();
        var textBox = CreateTextBox();
        
        Console.WriteLine(""=== 创建UI界面 === "");
        button.Render();
        textBox.Render();
        Console.WriteLine(""按钮样式: "" + button.GetStyle());
        Console.WriteLine(""================ "");
    }
}

// Windows工厂
public class WindowsFactory : IUIFactory
{
    public IButton CreateButton() => new WindowsButton();
    public ITextBox CreateTextBox() => new WindowsTextBox();
}

// Mac工厂
public class MacFactory : IUIFactory
{
    public IButton CreateButton() => new MacButton();
    public ITextBox CreateTextBox() => new MacTextBox();
}

// Linux工厂
public class LinuxFactory : IUIFactory
{
    public IButton CreateButton() => new LinuxButton();
    public ITextBox CreateTextBox() => new LinuxTextBox();
}

// 使用示例
var windowsFactory = new WindowsFactory();
windowsFactory.CreateUI();

var macFactory = new MacFactory();
var macButton = macFactory.CreateButton();
var macTextBox = macFactory.CreateTextBox();
macButton.Click();
macTextBox.SetText(""Hello from Mac!"");",
                    @"// 示例2: 数据库抽象工厂
public interface IConnection 
{ 
    void Connect(); 
    void Disconnect();
    bool IsConnected { get; }
}

public interface ICommand 
{ 
    void Execute(string query);
    void SetConnection(IConnection connection);
}

public class SqlConnection : IConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""正在连接SQL Server..."");
        IsConnected = true;
        Console.WriteLine(""SQL Server连接成功"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""断开SQL Server连接"");
        IsConnected = false;
    }
}

public class SqlCommand : ICommand
{
    private IConnection? _connection;
    
    public void SetConnection(IConnection connection) => _connection = connection;
    
    public void Execute(string query)
    {
        if (_connection == null || !_connection.IsConnected)
        {
            Console.WriteLine(""错误: 数据库未连接"");
            return;
        }
        Console.WriteLine($""执行SQL命令: {query}"");
    }
}

public class OracleConnection : IConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""正在连接Oracle..."");
        IsConnected = true;
        Console.WriteLine(""Oracle连接成功"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""断开Oracle连接"");
        IsConnected = false;
    }
}

public class OracleCommand : ICommand
{
    private IConnection? _connection;
    
    public void SetConnection(IConnection connection) => _connection = connection;
    
    public void Execute(string query)
    {
        if (_connection == null || !_connection.IsConnected)
        {
            Console.WriteLine(""错误: 数据库未连接"");
            return;
        }
        Console.WriteLine($""执行Oracle命令: {query}"");
    }
}

public interface IDatabaseFactory
{
    IConnection CreateConnection();
    ICommand CreateCommand();
}

public class SqlFactory : IDatabaseFactory
{
    public IConnection CreateConnection() => new SqlConnection();
    public ICommand CreateCommand() => new SqlCommand();
}

public class OracleFactory : IDatabaseFactory
{
    public IConnection CreateConnection() => new OracleConnection();
    public ICommand CreateCommand() => new OracleCommand();
}

// 使用
var sqlFactory = new SqlFactory();
var sqlConnection = sqlFactory.CreateConnection();
var sqlCommand = sqlFactory.CreateCommand();
sqlConnection.Connect();
sqlCommand.SetConnection(sqlConnection);
sqlCommand.Execute(""SELECT * FROM Users"");
sqlConnection.Disconnect();",
                    @"// 示例3: 主题工厂
public interface ITheme 
{ 
    void Apply();
    string GetName();
}

public interface IColorScheme 
{ 
    void Apply();
    string GetPrimaryColor();
    string GetSecondaryColor();
}

public class DarkTheme : ITheme
{
    public void Apply() => Console.WriteLine(""应用深色主题"");
    public string GetName() => ""深色主题"";
}

public class DarkColorScheme : IColorScheme
{
    public void Apply() => Console.WriteLine(""应用深色配色方案"");
    public string GetPrimaryColor() => ""#212121"";
    public string GetSecondaryColor() => ""#424242"";
}

public class LightTheme : ITheme
{
    public void Apply() => Console.WriteLine(""应用浅色主题"");
    public string GetName() => ""浅色主题"";
}

public class LightColorScheme : IColorScheme
{
    public void Apply() => Console.WriteLine(""应用浅色配色方案"");
    public string GetPrimaryColor() => ""#FFFFFF"";
    public string GetSecondaryColor() => ""#F5F5F5"";
}

public class BlueTheme : ITheme
{
    public void Apply() => Console.WriteLine(""应用蓝色主题"");
    public string GetName() => ""蓝色主题"";
}

public class BlueColorScheme : IColorScheme
{
    public void Apply() => Console.WriteLine(""应用蓝色配色方案"");
    public string GetPrimaryColor() => ""#2196F3"";
    public string GetSecondaryColor() => ""#64B5F6"";
}

public interface IThemeFactory
{
    ITheme CreateTheme();
    IColorScheme CreateColorScheme();
}

public class DarkThemeFactory : IThemeFactory
{
    public ITheme CreateTheme() => new DarkTheme();
    public IColorScheme CreateColorScheme() => new DarkColorScheme();
}

public class LightThemeFactory : IThemeFactory
{
    public ITheme CreateTheme() => new LightTheme();
    public IColorScheme CreateColorScheme() => new LightColorScheme();
}

public class BlueThemeFactory : IThemeFactory
{
    public ITheme CreateTheme() => new BlueTheme();
    public IColorScheme CreateColorScheme() => new BlueColorScheme();
}

// 使用
var darkFactory = new DarkThemeFactory();
var theme = darkFactory.CreateTheme();
var colorScheme = darkFactory.CreateColorScheme();
theme.Apply();
colorScheme.Apply();
Console.WriteLine($""主题: {theme.GetName()}, 主色: {colorScheme.GetPrimaryColor()}"");"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: UI Component Factory (Cross-platform UI Components)
public interface IButton 
{ 
    void Render();
    void Click();
    string GetStyle();
}

public interface ITextBox 
{ 
    void Render();
    void SetText(string text);
    string GetText();
}

// Windows Platform Components
public class WindowsButton : IButton
{
    public void Render() => Console.WriteLine(""Render Windows style button (Fluent Design)"");
    
    public void Click()
    {
        Console.WriteLine(""Windows button clicked"");
    }
    
    public string GetStyle() => ""Windows Fluent Design"";
}

public class WindowsTextBox : ITextBox
{
    private string _text = string.Empty;
    
    public void Render() => Console.WriteLine(""Render Windows style textbox (rounded corners)"");
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""Windows textbox content set: {text}"");
    }
    
    public string GetText() => _text;
}

// Mac Platform Components
public class MacButton : IButton
{
    public void Render() => Console.WriteLine(""Render Mac style button (rounded design)"");
    
    public void Click()
    {
        Console.WriteLine(""Mac button clicked"");
    }
    
    public string GetStyle() => ""macOS Big Sur Style"";
}

public class MacTextBox : ITextBox
{
    private string _text = string.Empty;
    
    public void Render() => Console.WriteLine(""Render Mac style textbox (glass effect)"");
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""Mac textbox content set: {text}"");
    }
    
    public string GetText() => _text;
}

// Linux Platform Components
public class LinuxButton : IButton
{
    public void Render() => Console.WriteLine(""Render Linux style button (GTK theme)"");
    
    public void Click()
    {
        Console.WriteLine(""Linux button clicked"");
    }
    
    public string GetStyle() => ""GTK Theme"";
}

public class LinuxTextBox : ITextBox
{
    private string _text = string.Empty;
    
    public void Render() => Console.WriteLine(""Render Linux style textbox (minimalist design)"");
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""Linux textbox content set: {text}"");
    }
    
    public string GetText() => _text;
}

// Abstract Factory Interface
public interface IUIFactory
{
    IButton CreateButton();
    ITextBox CreateTextBox();
    
    // Create complete UI interface
    void CreateUI()
    {
        var button = CreateButton();
        var textBox = CreateTextBox();
        
        Console.WriteLine(""=== Creating UI Interface === "");
        button.Render();
        textBox.Render();
        Console.WriteLine(""Button Style: "" + button.GetStyle());
        Console.WriteLine(""================ "");
    }
}

// Windows Factory
public class WindowsFactory : IUIFactory
{
    public IButton CreateButton() => new WindowsButton();
    public ITextBox CreateTextBox() => new WindowsTextBox();
}

// Mac Factory
public class MacFactory : IUIFactory
{
    public IButton CreateButton() => new MacButton();
    public ITextBox CreateTextBox() => new MacTextBox();
}

// Linux Factory
public class LinuxFactory : IUIFactory
{
    public IButton CreateButton() => new LinuxButton();
    public ITextBox CreateTextBox() => new LinuxTextBox();
}

// Usage
var windowsFactory = new WindowsFactory();
windowsFactory.CreateUI();

var macFactory = new MacFactory();
var macButton = macFactory.CreateButton();
var macTextBox = macFactory.CreateTextBox();
macButton.Click();
macTextBox.SetText(""Hello from Mac!"");",
                    @"// Example 2: Database Abstract Factory
public interface IConnection 
{ 
    void Connect(); 
    void Disconnect();
    bool IsConnected { get; }
}

public interface ICommand 
{ 
    void Execute(string query);
    void SetConnection(IConnection connection);
}

public class SqlConnection : IConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""Connecting to SQL Server..."");
        IsConnected = true;
        Console.WriteLine(""SQL Server connected successfully"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""Disconnecting from SQL Server"");
        IsConnected = false;
    }
}

public class SqlCommand : ICommand
{
    private IConnection? _connection;
    
    public void SetConnection(IConnection connection) => _connection = connection;
    
    public void Execute(string query)
    {
        if (_connection == null || !_connection.IsConnected)
        {
            Console.WriteLine(""Error: Database not connected"");
            return;
        }
        Console.WriteLine($""Executing SQL Command: {query}"");
    }
}

public class OracleConnection : IConnection
{
    public bool IsConnected { get; private set; }
    
    public void Connect()
    {
        Console.WriteLine(""Connecting to Oracle..."");
        IsConnected = true;
        Console.WriteLine(""Oracle connected successfully"");
    }
    
    public void Disconnect()
    {
        Console.WriteLine(""Disconnecting from Oracle"");
        IsConnected = false;
    }
}

public class OracleCommand : ICommand
{
    private IConnection? _connection;
    
    public void SetConnection(IConnection connection) => _connection = connection;
    
    public void Execute(string query)
    {
        if (_connection == null || !_connection.IsConnected)
        {
            Console.WriteLine(""Error: Database not connected"");
            return;
        }
        Console.WriteLine($""Executing Oracle Command: {query}"");
    }
}

public interface IDatabaseFactory
{
    IConnection CreateConnection();
    ICommand CreateCommand();
}

public class SqlFactory : IDatabaseFactory
{
    public IConnection CreateConnection() => new SqlConnection();
    public ICommand CreateCommand() => new SqlCommand();
}

public class OracleFactory : IDatabaseFactory
{
    public IConnection CreateConnection() => new OracleConnection();
    public ICommand CreateCommand() => new OracleCommand();
}

// Usage
var sqlFactory = new SqlFactory();
var sqlConnection = sqlFactory.CreateConnection();
var sqlCommand = sqlFactory.CreateCommand();
sqlConnection.Connect();
sqlCommand.SetConnection(sqlConnection);
sqlCommand.Execute(""SELECT * FROM Users"");
sqlConnection.Disconnect();",
                    @"// Example 3: Theme Factory
public interface ITheme 
{ 
    void Apply();
    string GetName();
}

public interface IColorScheme 
{ 
    void Apply();
    string GetPrimaryColor();
    string GetSecondaryColor();
}

public class DarkTheme : ITheme
{
    public void Apply() => Console.WriteLine(""Apply Dark Theme"");
    public string GetName() => ""Dark Theme"";
}

public class DarkColorScheme : IColorScheme
{
    public void Apply() => Console.WriteLine(""Apply Dark Color Scheme"");
    public string GetPrimaryColor() => ""#212121"";
    public string GetSecondaryColor() => ""#424242"";
}

public class LightTheme : ITheme
{
    public void Apply() => Console.WriteLine(""Apply Light Theme"");
    public string GetName() => ""Light Theme"";
}

public class LightColorScheme : IColorScheme
{
    public void Apply() => Console.WriteLine(""Apply Light Color Scheme"");
    public string GetPrimaryColor() => ""#FFFFFF"";
    public string GetSecondaryColor() => ""#F5F5F5"";
}

public class BlueTheme : ITheme
{
    public void Apply() => Console.WriteLine(""Apply Blue Theme"");
    public string GetName() => ""Blue Theme"";
}

public class BlueColorScheme : IColorScheme
{
    public void Apply() => Console.WriteLine(""Apply Blue Color Scheme"");
    public string GetPrimaryColor() => ""#2196F3"";
    public string GetSecondaryColor() => ""#64B5F6"";
}

public interface IThemeFactory
{
    ITheme CreateTheme();
    IColorScheme CreateColorScheme();
}

public class DarkThemeFactory : IThemeFactory
{
    public ITheme CreateTheme() => new DarkTheme();
    public IColorScheme CreateColorScheme() => new DarkColorScheme();
}

public class LightThemeFactory : IThemeFactory
{
    public ITheme CreateTheme() => new LightTheme();
    public IColorScheme CreateColorScheme() => new LightColorScheme();
}

public class BlueThemeFactory : IThemeFactory
{
    public ITheme CreateTheme() => new BlueTheme();
    public IColorScheme CreateColorScheme() => new BlueColorScheme();
}

// Usage
var darkFactory = new DarkThemeFactory();
var theme = darkFactory.CreateTheme();
var colorScheme = darkFactory.CreateColorScheme();
theme.Apply();
colorScheme.Apply();
Console.WriteLine($""Theme: {theme.GetName()}, Primary Color: {colorScheme.GetPrimaryColor()}"");"
                }
            };
        }

        private DesignPattern CreateBuilderPattern()
        {
            return new DesignPattern
            {
                Id = "builder",
                Name = "建造者模式",
                NameEn = "Builder Pattern",
                Category = PatternCategory.Creational,
                Description = "建造者模式将一个复杂对象的构建与其表示分离，使得同样的构建过程可以创建不同的表示。它通过一步步构建复杂对象，提供灵活的方式来创建各种配置的对象。",
                DescriptionEn = "The Builder pattern separates the construction of a complex object from its representation, allowing the same construction process to create different representations. It builds complex objects step by step, providing a flexible way to create objects with various configurations.",
                Function = "1. 分离复杂对象的构建过程\n2. 支持逐步构建对象\n3. 可以创建不同配置的对象\n4. 隐藏对象的内部表示",
                FunctionEn = "1. Separate complex object construction\n2. Support step-by-step object building\n3. Create objects with different configurations\n4. Hide object internal representation",
                LifeExample = "就像建造房子，建造者模式就像建筑队。你可以告诉建筑队你想要什么样的房子（3室2厅、带花园、现代风格），建筑队会按照你的要求一步步建造，最终给你一个完整的房子。",
                LifeExampleEn = "Like building a house, the Builder pattern is like a construction team. You tell the team what kind of house you want (3 bedrooms, 2 bathrooms, with garden, modern style), and they build it step by step according to your requirements, finally giving you a complete house.",
                Examples = new List<string>
                {
                    @"// 示例1: 电脑配置建造者
public class Computer
{
    public string CPU { get; set; }
    public string RAM { get; set; }
    public string Storage { get; set; }
    public string GPU { get; set; }
    
    public void Display() => 
        Console.WriteLine($""CPU: {CPU}, RAM: {RAM}, Storage: {Storage}, GPU: {GPU}"");
}

public class ComputerBuilder
{
    private Computer _computer = new Computer();
    
    public ComputerBuilder SetCPU(string cpu) { _computer.CPU = cpu; return this; }
    public ComputerBuilder SetRAM(string ram) { _computer.RAM = ram; return this; }
    public ComputerBuilder SetStorage(string storage) { _computer.Storage = storage; return this; }
    public ComputerBuilder SetGPU(string gpu) { _computer.GPU = gpu; return this; }
    
    public Computer Build() => _computer;
}

// 使用
var computer = new ComputerBuilder()
    .SetCPU(""Intel i7"")
    .SetRAM(""16GB"")
    .SetStorage(""512GB SSD"")
    .SetGPU(""RTX 3080"")
    .Build();
computer.Display();",
                    @"// 示例2: 邮件建造者
public class Email
{
    public string To { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<string> Attachments { get; set; } = new();
    public bool IsHtml { get; set; }
    public int Priority { get; set; } = 1;
    
    public void Send()
    {
        Console.WriteLine($""发送邮件"");
        Console.WriteLine($""发件人: {From}"");
        Console.WriteLine($""收件人: {To}"");
        Console.WriteLine($""主题: {Subject}"");
        Console.WriteLine($""内容: {Body}"");
        Console.WriteLine($""附件数量: {Attachments.Count}"");
        Console.WriteLine($""HTML格式: {IsHtml}"");
        Console.WriteLine($""优先级: {Priority}"");
    }
}

public class EmailBuilder
{
    private Email _email = new Email();
    
    public EmailBuilder To(string to) 
    { 
        if (string.IsNullOrEmpty(to))
            throw new ArgumentException(""收件人不能为空"");
        _email.To = to; 
        return this; 
    }
    
    public EmailBuilder From(string from) 
    { 
        if (string.IsNullOrEmpty(from))
            throw new ArgumentException(""发件人不能为空"");
        _email.From = from; 
        return this; 
    }
    
    public EmailBuilder Subject(string subject) 
    { 
        _email.Subject = subject ?? ""无主题""; 
        return this; 
    }
    
    public EmailBuilder Body(string body) 
    { 
        _email.Body = body ?? """"; 
        return this; 
    }
    
    public EmailBuilder AddAttachment(string file) 
    { 
        if (!string.IsNullOrEmpty(file))
            _email.Attachments.Add(file); 
        return this; 
    }
    
    public EmailBuilder SetHtml(bool isHtml)
    {
        _email.IsHtml = isHtml;
        return this;
    }
    
    public EmailBuilder SetPriority(int priority)
    {
        _email.Priority = Math.Max(1, Math.Min(5, priority));
        return this;
    }
    
    public Email Build()
    {
        if (string.IsNullOrEmpty(_email.To) || string.IsNullOrEmpty(_email.From))
            throw new InvalidOperationException(""邮件必须包含发件人和收件人"");
        return _email;
    }
}

// 使用
var email = new EmailBuilder()
    .From(""sender@example.com"")
    .To(""receiver@example.com"")
    .Subject(""重要通知"")
    .Body(""这是一封测试邮件"")
    .AddAttachment(""document.pdf"")
    .AddAttachment(""image.jpg"")
    .SetHtml(true)
    .SetPriority(3)
    .Build();
email.Send();",
                    @"// 示例3: SQL查询建造者
public class SqlQuery
{
    public string Select { get; set; } = ""*"";
    public string From { get; set; } = string.Empty;
    public List<string> WhereConditions { get; set; } = new();
    public List<string> OrderByColumns { get; set; } = new();
    public int? Limit { get; set; }
    public int? Offset { get; set; }
    
    public override string ToString()
    {
        if (string.IsNullOrEmpty(From))
            throw new InvalidOperationException(""FROM子句不能为空"");
        
        var query = $""SELECT {Select} FROM {From}"";
        
        if (WhereConditions.Count > 0)
        {
            query += $"" WHERE {string.Join("" AND "", WhereConditions)}"";
        }
        
        if (OrderByColumns.Count > 0)
        {
            query += $"" ORDER BY {string.Join("", "", OrderByColumns)}"";
        }
        
        if (Limit.HasValue)
        {
            query += $"" LIMIT {Limit.Value}"";
        }
        
        if (Offset.HasValue)
        {
            query += $"" OFFSET {Offset.Value}"";
        }
        
        return query;
    }
}

public class SqlQueryBuilder
{
    private SqlQuery _query = new SqlQuery();
    
    public SqlQueryBuilder Select(string columns) 
    { 
        _query.Select = columns ?? ""*""; 
        return this; 
    }
    
    public SqlQueryBuilder From(string table) 
    { 
        if (string.IsNullOrEmpty(table))
            throw new ArgumentException(""表名不能为空"");
        _query.From = table; 
        return this; 
    }
    
    public SqlQueryBuilder Where(string condition) 
    { 
        if (!string.IsNullOrEmpty(condition))
            _query.WhereConditions.Add(condition); 
        return this; 
    }
    
    public SqlQueryBuilder OrderBy(string column, bool ascending = true) 
    { 
        if (!string.IsNullOrEmpty(column))
            _query.OrderByColumns.Add($""{column} {(ascending ? ""ASC"" : ""DESC"")}""); 
        return this; 
    }
    
    public SqlQueryBuilder Limit(int limit)
    {
        _query.Limit = Math.Max(1, limit);
        return this;
    }
    
    public SqlQueryBuilder Offset(int offset)
    {
        _query.Offset = Math.Max(0, offset);
        return this;
    }
    
    public SqlQuery Build() => _query;
}

// 使用
var query1 = new SqlQueryBuilder()
    .Select(""Id, Name, Email"")
    .From(""Users"")
    .Where(""Age > 18"")
    .Where(""Status = 'Active'"")
    .OrderBy(""Name"", true)
    .OrderBy(""CreatedDate"", false)
    .Limit(10)
    .Offset(0)
    .Build();
Console.WriteLine(query1);

var query2 = new SqlQueryBuilder()
    .Select(""*"")
    .From(""Products"")
    .Where(""Price > 100"")
    .OrderBy(""Price"")
    .Limit(20)
    .Build();
Console.WriteLine(query2);"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Computer Configuration Builder
public class Computer
{
    public string CPU { get; set; }
    public string RAM { get; set; }
    public string Storage { get; set; }
    public string GPU { get; set; }
    
    public void Display() => 
        Console.WriteLine($""CPU: {CPU}, RAM: {RAM}, Storage: {Storage}, GPU: {GPU}"");
}

public class ComputerBuilder
{
    private Computer _computer = new Computer();
    
    public ComputerBuilder SetCPU(string cpu) { _computer.CPU = cpu; return this; }
    public ComputerBuilder SetRAM(string ram) { _computer.RAM = ram; return this; }
    public ComputerBuilder SetStorage(string storage) { _computer.Storage = storage; return this; }
    public ComputerBuilder SetGPU(string gpu) { _computer.GPU = gpu; return this; }
    
    public Computer Build() => _computer;
}

// Usage
var computer = new ComputerBuilder()
    .SetCPU(""Intel i7"")
    .SetRAM(""16GB"")
    .SetStorage(""512GB SSD"")
    .SetGPU(""RTX 3080"")
    .Build();
computer.Display();",
                    @"// Example 2: Email Builder
public class Email
{
    public string To { get; set; } = string.Empty;
    public string From { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<string> Attachments { get; set; } = new();
    public bool IsHtml { get; set; }
    public int Priority { get; set; } = 1;
    
    public void Send()
    {
        Console.WriteLine($""Sending Email"");
        Console.WriteLine($""From: {From}"");
        Console.WriteLine($""To: {To}"");
        Console.WriteLine($""Subject: {Subject}"");
        Console.WriteLine($""Body: {Body}"");
        Console.WriteLine($""Attachments: {Attachments.Count}"");
        Console.WriteLine($""HTML Format: {IsHtml}"");
        Console.WriteLine($""Priority: {Priority}"");
    }
}

public class EmailBuilder
{
    private Email _email = new Email();
    
    public EmailBuilder To(string to) 
    { 
        if (string.IsNullOrEmpty(to))
            throw new ArgumentException(""Recipient cannot be empty"");
        _email.To = to; 
        return this; 
    }
    
    public EmailBuilder From(string from) 
    { 
        if (string.IsNullOrEmpty(from))
            throw new ArgumentException(""Sender cannot be empty"");
        _email.From = from; 
        return this; 
    }
    
    public EmailBuilder Subject(string subject) 
    { 
        _email.Subject = subject ?? ""No Subject""; 
        return this; 
    }
    
    public EmailBuilder Body(string body) 
    { 
        _email.Body = body ?? """"; 
        return this; 
    }
    
    public EmailBuilder AddAttachment(string file) 
    { 
        if (!string.IsNullOrEmpty(file))
            _email.Attachments.Add(file); 
        return this; 
    }
    
    public EmailBuilder SetHtml(bool isHtml)
    {
        _email.IsHtml = isHtml;
        return this;
    }
    
    public EmailBuilder SetPriority(int priority)
    {
        _email.Priority = Math.Max(1, Math.Min(5, priority));
        return this;
    }
    
    public Email Build()
    {
        if (string.IsNullOrEmpty(_email.To) || string.IsNullOrEmpty(_email.From))
            throw new InvalidOperationException(""Email must have sender and recipient"");
        return _email;
    }
}

// Usage
var email = new EmailBuilder()
    .From(""sender@example.com"")
    .To(""receiver@example.com"")
    .Subject(""Important Notice"")
    .Body(""This is a test email"")
    .AddAttachment(""document.pdf"")
    .AddAttachment(""image.jpg"")
    .SetHtml(true)
    .SetPriority(3)
    .Build();
email.Send();",
                    @"// Example 3: SQL Query Builder
public class SqlQuery
{
    public string Select { get; set; } = ""*"";
    public string From { get; set; } = string.Empty;
    public List<string> WhereConditions { get; set; } = new();
    public List<string> OrderByColumns { get; set; } = new();
    public int? Limit { get; set; }
    public int? Offset { get; set; }
    
    public override string ToString()
    {
        if (string.IsNullOrEmpty(From))
            throw new InvalidOperationException(""FROM clause cannot be empty"");
        
        var query = $""SELECT {Select} FROM {From}"";
        
        if (WhereConditions.Count > 0)
        {
            query += $"" WHERE {string.Join("" AND "", WhereConditions)}"";
        }
        
        if (OrderByColumns.Count > 0)
        {
            query += $"" ORDER BY {string.Join("", "", OrderByColumns)}"";
        }
        
        if (Limit.HasValue)
        {
            query += $"" LIMIT {Limit.Value}"";
        }
        
        if (Offset.HasValue)
        {
            query += $"" OFFSET {Offset.Value}"";
        }
        
        return query;
    }
}

public class SqlQueryBuilder
{
    private SqlQuery _query = new SqlQuery();
    
    public SqlQueryBuilder Select(string columns) 
    { 
        _query.Select = columns ?? ""*""; 
        return this; 
    }
    
    public SqlQueryBuilder From(string table) 
    { 
        if (string.IsNullOrEmpty(table))
            throw new ArgumentException(""Table name cannot be empty"");
        _query.From = table; 
        return this; 
    }
    
    public SqlQueryBuilder Where(string condition) 
    { 
        if (!string.IsNullOrEmpty(condition))
            _query.WhereConditions.Add(condition); 
        return this; 
    }
    
    public SqlQueryBuilder OrderBy(string column, bool ascending = true) 
    { 
        if (!string.IsNullOrEmpty(column))
            _query.OrderByColumns.Add($""{column} {(ascending ? ""ASC"" : ""DESC"")}""); 
        return this; 
    }
    
    public SqlQueryBuilder Limit(int limit)
    {
        _query.Limit = Math.Max(1, limit);
        return this;
    }
    
    public SqlQueryBuilder Offset(int offset)
    {
        _query.Offset = Math.Max(0, offset);
        return this;
    }
    
    public SqlQuery Build() => _query;
}

// Usage
var query1 = new SqlQueryBuilder()
    .Select(""Id, Name, Email"")
    .From(""Users"")
    .Where(""Age > 18"")
    .Where(""Status = 'Active'"")
    .OrderBy(""Name"", true)
    .OrderBy(""CreatedDate"", false)
    .Limit(10)
    .Offset(0)
    .Build();
Console.WriteLine(query1);

var query2 = new SqlQueryBuilder()
    .Select(""*"")
    .From(""Products"")
    .Where(""Price > 100"")
    .OrderBy(""Price"")
    .Limit(20)
    .Build();
Console.WriteLine(query2);"
                }
            };
        }

        private DesignPattern CreatePrototypePattern()
        {
            return new DesignPattern
            {
                Id = "prototype",
                Name = "原型模式",
                NameEn = "Prototype Pattern",
                Category = PatternCategory.Creational,
                Description = "原型模式通过复制现有实例来创建新实例，而不是通过新建类的方式。它允许动态添加或删除原型，并且可以指定新对象的一些细节值。",
                DescriptionEn = "The Prototype pattern creates new instances by copying existing instances rather than creating new classes. It allows dynamically adding or removing prototypes and can specify some detail values for new objects.",
                Function = "1. 通过克隆创建对象\n2. 避免重复的初始化代码\n3. 动态配置对象\n4. 提高对象创建效率",
                FunctionEn = "1. Create objects by cloning\n2. Avoid duplicate initialization code\n3. Dynamically configure objects\n4. Improve object creation efficiency",
                LifeExample = "就像复印机，你有一份原始文档（原型），需要多份时不需要重新手写，只需要用复印机复制（克隆）即可。每份副本都是独立的，可以单独修改。",
                LifeExampleEn = "Like a photocopier - you have an original document (prototype), and when you need multiple copies, you don't need to rewrite them by hand, just use the copier to duplicate (clone) them. Each copy is independent and can be modified separately.",
                Examples = new List<string>
                {
                    @"// 示例1: 图形原型克隆
public abstract class Shape
{
    public string Color { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public abstract Shape Clone();
    public abstract void Draw();
}

public class Circle : Shape
{
    public int Radius { get; set; }
    public override Shape Clone() => new Circle { Color = Color, X = X, Y = Y, Radius = Radius };
    public override void Draw() => Console.WriteLine($""绘制圆形: 颜色={Color}, 位置=({X},{Y}), 半径={Radius}"");
}

var original = new Circle { Color = ""红色"", X = 10, Y = 20, Radius = 5 };
var cloned = original.Clone();
cloned.X = 30;
original.Draw();
cloned.Draw();",
                    @"// 示例2: 简历原型
public class Resume : ICloneable
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public Dictionary<string, string> WorkExperience { get; set; } = new();
    
    public Resume Clone()
    {
        return new Resume
        {
            Name = this.Name,
            Email = this.Email,
            Phone = this.Phone,
            Address = this.Address,
            Skills = new List<string>(this.Skills),
            WorkExperience = new Dictionary<string, string>(this.WorkExperience)
        };
    }
    
    public void Display()
    {
        Console.WriteLine($""姓名: {Name}"");
        Console.WriteLine($""邮箱: {Email}"");
        Console.WriteLine($""电话: {Phone}"");
        Console.WriteLine($""地址: {Address}"");
        Console.WriteLine($""技能: {string.Join("", "", Skills)}"");
        Console.WriteLine($""工作经验: {WorkExperience.Count} 项"");
    }
}

// 使用
var template = new Resume 
{ 
    Name = ""张三"", 
    Email = ""zhang@example.com"",
    Phone = ""13800138000"",
    Address = ""北京市朝阳区"",
    Skills = new List<string> { ""C#"", ""Java"", ""Python"" },
    WorkExperience = new Dictionary<string, string>
    {
        { ""2020-2022"", ""软件工程师 - ABC公司"" },
        { ""2022-至今"", ""高级软件工程师 - XYZ公司"" }
    }
};

var resume1 = template.Clone();
resume1.Name = ""李四"";
resume1.Email = ""li@example.com"";
resume1.Display();

var resume2 = template.Clone();
resume2.Name = ""王五"";
resume2.Skills.Add(""JavaScript"");
resume2.Display();",
                    @"// 示例3: 游戏角色原型
public class GameCharacter : ICloneable
{
    public string Name { get; set; } = string.Empty;
    public string CharacterClass { get; set; } = string.Empty;
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Level { get; set; } = 1;
    public List<string> Skills { get; set; } = new();
    public Dictionary<string, int> Equipment { get; set; } = new();
    
    public GameCharacter Clone()
    {
        return new GameCharacter
        {
            Name = this.Name,
            CharacterClass = this.CharacterClass,
            Health = this.Health,
            MaxHealth = this.MaxHealth,
            Attack = this.Attack,
            Defense = this.Defense,
            Level = this.Level,
            Skills = new List<string>(this.Skills),
            Equipment = new Dictionary<string, int>(this.Equipment)
        };
    }
    
    public void Display()
    {
        Console.WriteLine($""角色: {Name} ({CharacterClass})"");
        Console.WriteLine($""等级: {Level}"");
        Console.WriteLine($""生命值: {Health}/{MaxHealth}"");
        Console.WriteLine($""攻击力: {Attack}"");
        Console.WriteLine($""防御力: {Defense}"");
        Console.WriteLine($""技能: {string.Join("", "", Skills)}"");
        Console.WriteLine($""装备数量: {Equipment.Count}"");
    }
    
    public void TakeDamage(int damage)
    {
        int actualDamage = Math.Max(1, damage - Defense);
        Health = Math.Max(0, Health - actualDamage);
        Console.WriteLine($""{Name}受到{actualDamage}点伤害，剩余生命值: {Health}"");
    }
}

// 使用
var warriorTemplate = new GameCharacter 
{ 
    Name = ""战士"",
    CharacterClass = ""Warrior"",
    Health = 100,
    MaxHealth = 100,
    Attack = 50,
    Defense = 30,
    Level = 5,
    Skills = new List<string> { ""重击"", ""冲锋"", ""格挡"" },
    Equipment = new Dictionary<string, int>
    {
        { ""剑"", 20 },
        { ""盾"", 15 },
        { ""盔甲"", 25 }
    }
};

var warrior1 = warriorTemplate.Clone();
warrior1.Name = ""战士1"";
warrior1.Display();

var warrior2 = warriorTemplate.Clone();
warrior2.Name = ""战士2"";
warrior2.Level = 3;
warrior2.Health = 80;
warrior2.TakeDamage(25);
warrior2.Display();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Shape Prototype
public abstract class Shape
{
    public string Color { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public abstract Shape Clone();
    public abstract void Draw();
}

public class Circle : Shape
{
    public int Radius { get; set; }
    public override Shape Clone() => new Circle { Color = Color, X = X, Y = Y, Radius = Radius };
    public override void Draw() => Console.WriteLine($""Draw Circle: Color={Color}, Position=({X},{Y}), Radius={Radius}"");
}

var original = new Circle { Color = ""Red"", X = 10, Y = 20, Radius = 5 };
var cloned = original.Clone();
cloned.X = 30;
original.Draw();
cloned.Draw();",
                    @"// Example 2: Resume Prototype
public class Resume : ICloneable
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<string> Skills { get; set; } = new();
    public Dictionary<string, string> WorkExperience { get; set; } = new();
    
    public Resume Clone()
    {
        return new Resume
        {
            Name = this.Name,
            Email = this.Email,
            Phone = this.Phone,
            Address = this.Address,
            Skills = new List<string>(this.Skills),
            WorkExperience = new Dictionary<string, string>(this.WorkExperience)
        };
    }
    
    public void Display()
    {
        Console.WriteLine($""Name: {Name}"");
        Console.WriteLine($""Email: {Email}"");
        Console.WriteLine($""Phone: {Phone}"");
        Console.WriteLine($""Address: {Address}"");
        Console.WriteLine($""Skills: {string.Join("", "", Skills)}"");
        Console.WriteLine($""Work Experience: {WorkExperience.Count} items"");
    }
}

// Usage
var template = new Resume 
{ 
    Name = ""John"", 
    Email = ""john@example.com"",
    Phone = ""123-456-7890"",
    Address = ""123 Main St, New York"",
    Skills = new List<string> { ""C#"", ""Java"", ""Python"" },
    WorkExperience = new Dictionary<string, string>
    {
        { ""2020-2022"", ""Software Engineer - ABC Corp"" },
        { ""2022-Present"", ""Senior Software Engineer - XYZ Inc"" }
    }
};

var resume1 = template.Clone();
resume1.Name = ""Jane"";
resume1.Email = ""jane@example.com"";
resume1.Display();

var resume2 = template.Clone();
resume2.Name = ""Bob"";
resume2.Skills.Add(""JavaScript"");
resume2.Display();",
                    @"// Example 3: Game Character Prototype
public class GameCharacter : ICloneable
{
    public string Name { get; set; } = string.Empty;
    public string CharacterClass { get; set; } = string.Empty;
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Level { get; set; } = 1;
    public List<string> Skills { get; set; } = new();
    public Dictionary<string, int> Equipment { get; set; } = new();
    
    public GameCharacter Clone()
    {
        return new GameCharacter
        {
            Name = this.Name,
            CharacterClass = this.CharacterClass,
            Health = this.Health,
            MaxHealth = this.MaxHealth,
            Attack = this.Attack,
            Defense = this.Defense,
            Level = this.Level,
            Skills = new List<string>(this.Skills),
            Equipment = new Dictionary<string, int>(this.Equipment)
        };
    }
    
    public void Display()
    {
        Console.WriteLine($""Character: {Name} ({CharacterClass})"");
        Console.WriteLine($""Level: {Level}"");
        Console.WriteLine($""Health: {Health}/{MaxHealth}"");
        Console.WriteLine($""Attack: {Attack}"");
        Console.WriteLine($""Defense: {Defense}"");
        Console.WriteLine($""Skills: {string.Join("", "", Skills)}"");
        Console.WriteLine($""Equipment: {Equipment.Count} items"");
    }
    
    public void TakeDamage(int damage)
    {
        int actualDamage = Math.Max(1, damage - Defense);
        Health = Math.Max(0, Health - actualDamage);
        Console.WriteLine($""{Name} takes {actualDamage} damage, remaining health: {Health}"");
    }
}

// Usage
var warriorTemplate = new GameCharacter 
{ 
    Name = ""Warrior"",
    CharacterClass = ""Warrior"",
    Health = 100,
    MaxHealth = 100,
    Attack = 50,
    Defense = 30,
    Level = 5,
    Skills = new List<string> { ""Heavy Strike"", ""Charge"", ""Block"" },
    Equipment = new Dictionary<string, int>
    {
        { ""Sword"", 20 },
        { ""Shield"", 15 },
        { ""Armor"", 25 }
    }
};

var warrior1 = warriorTemplate.Clone();
warrior1.Name = ""Warrior1"";
warrior1.Display();

var warrior2 = warriorTemplate.Clone();
warrior2.Name = ""Warrior2"";
warrior2.Level = 3;
warrior2.Health = 80;
warrior2.TakeDamage(25);
warrior2.Display();"
                }
            };
        }

        // 由于篇幅限制，以下模式使用简化版本
        // 实际应用中需要为每个模式提供完整的描述、功能、生活举例和3个详细代码示例
        
        private DesignPattern CreateAdapterPattern()
        {
            return new DesignPattern
            {
                Id = "adapter",
                Name = "适配器模式",
                NameEn = "Adapter Pattern",
                Category = PatternCategory.Structural,
                Description = "适配器模式将一个类的接口转换成客户希望的另一个接口。适配器让原本接口不兼容的类可以合作无间。",
                DescriptionEn = "The Adapter pattern converts the interface of a class into another interface clients expect. Adapter lets classes work together that couldn't otherwise because of incompatible interfaces.",
                Function = "1. 接口转换\n2. 让不兼容的类协同工作\n3. 提高类的复用性\n4. 增加类的透明性",
                FunctionEn = "1. Interface conversion\n2. Enable incompatible classes to work together\n3. Improve class reusability\n4. Increase class transparency",
                LifeExample = "就像电源适配器，中国的电器（220V）不能直接插到美国的插座（110V）上，需要一个适配器来转换电压，让电器能够正常工作。",
                LifeExampleEn = "Like a power adapter - Chinese appliances (220V) can't plug directly into American sockets (110V), you need an adapter to convert the voltage so the appliance can work properly.",
                Examples = new List<string>
                {
                    @"// 示例1: 媒体播放器适配器（支持多种格式）
public interface IMediaPlayer 
{ 
    void Play(string audioType, string fileName);
    bool CanPlay(string audioType);
}

public interface IAdvancedMediaPlayer 
{ 
    void PlayVlc(string fileName);
    void PlayMp4(string fileName);
    void PlayAvi(string fileName);
}

// 高级播放器实现
public class VlcPlayer : IAdvancedMediaPlayer
{
    public void PlayVlc(string fileName) 
    {
        Console.WriteLine($""VLC播放器正在播放: {fileName}"");
        Console.WriteLine(""  格式: VLC"");
        Console.WriteLine(""  状态: 播放中..."");
    }
    
    public void PlayMp4(string fileName) 
    {
        Console.WriteLine($""VLC播放器正在播放: {fileName}"");
        Console.WriteLine(""  格式: MP4"");
    }
    
    public void PlayAvi(string fileName) 
    {
        Console.WriteLine($""VLC播放器正在播放: {fileName}"");
        Console.WriteLine(""  格式: AVI"");
    }
}

public class Mp4Player : IAdvancedMediaPlayer
{
    public void PlayVlc(string fileName) { }
    
    public void PlayMp4(string fileName)
    {
        Console.WriteLine($""MP4播放器正在播放: {fileName}"");
        Console.WriteLine(""  格式: MP4"");
        Console.WriteLine(""  状态: 播放中..."");
    }
    
    public void PlayAvi(string fileName) { }
}

// 媒体适配器
public class MediaAdapter : IMediaPlayer
{
    private IAdvancedMediaPlayer _advancedPlayer;
    
    public MediaAdapter(string audioType) 
    {
        if (audioType.Equals(""vlc"", StringComparison.OrdinalIgnoreCase))
            _advancedPlayer = new VlcPlayer();
        else if (audioType.Equals(""mp4"", StringComparison.OrdinalIgnoreCase))
            _advancedPlayer = new Mp4Player();
    }
    
    public void Play(string audioType, string fileName)
    {
        if (_advancedPlayer == null)
        {
            Console.WriteLine($""不支持的格式: {audioType}"");
            return;
        }
        
        switch (audioType.ToLower())
        {
            case ""vlc"":
                _advancedPlayer.PlayVlc(fileName);
                break;
            case ""mp4"":
                _advancedPlayer.PlayMp4(fileName);
                break;
            case ""avi"":
                _advancedPlayer.PlayAvi(fileName);
                break;
            default:
                Console.WriteLine($""不支持的格式: {audioType}"");
                break;
        }
    }
    
    public bool CanPlay(string audioType)
    {
        return audioType.ToLower() is ""vlc"" or ""mp4"" or ""avi"";
    }
}

// 音频播放器（使用适配器）
public class AudioPlayer : IMediaPlayer
{
    private MediaAdapter? _adapter;
    
    public void Play(string audioType, string fileName)
    {
        if (audioType.Equals(""mp3"", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($""播放MP3文件: {fileName}"");
            Console.WriteLine(""  格式: MP3"");
            Console.WriteLine(""  状态: 播放中..."");
        }
        else if (CanPlay(audioType))
        {
            _adapter = new MediaAdapter(audioType);
            _adapter.Play(audioType, fileName);
        }
        else
        {
            Console.WriteLine($""不支持的媒体格式: {audioType}"");
        }
    }
    
    public bool CanPlay(string audioType)
    {
        if (audioType.Equals(""mp3"", StringComparison.OrdinalIgnoreCase))
            return true;
        
        _adapter = new MediaAdapter(audioType);
        return _adapter.CanPlay(audioType);
    }
}

// 使用示例
var player = new AudioPlayer();
player.Play(""mp3"", ""song.mp3"");
player.Play(""vlc"", ""movie.vlc"");
player.Play(""mp4"", ""video.mp4"");",
                    @"// 示例2: 第三方支付适配器（统一支付接口）
public interface IPaymentProcessor 
{ 
    bool ProcessPayment(decimal amount, string currency);
    string GetPaymentMethod();
    bool ValidatePayment(decimal amount);
}

// 第三方支付服务（不兼容的接口）
public class AlipayService
{
    public void AlipayPay(decimal rmbAmount)
    {
        Console.WriteLine($""支付宝支付: {rmbAmount} 元"");
        Console.WriteLine(""  支付方式: 支付宝"");
        Console.WriteLine(""  状态: 支付成功"");
    }
    
    public bool CheckBalance(decimal amount)
    {
        Console.WriteLine($""检查支付宝余额: {amount} 元"");
        return amount <= 10000; // 假设余额检查
    }
}

public class WeChatPayService
{
    public void WeChatPay(decimal rmbAmount)
    {
        Console.WriteLine($""微信支付: {rmbAmount} 元"");
        Console.WriteLine(""  支付方式: 微信"");
        Console.WriteLine(""  状态: 支付成功"");
    }
    
    public bool VerifyAmount(decimal amount)
    {
        Console.WriteLine($""验证微信支付金额: {amount} 元"");
        return amount > 0 && amount <= 50000;
    }
}

// 支付宝适配器
public class AlipayAdapter : IPaymentProcessor
{
    private AlipayService _alipay = new AlipayService();
    
    public bool ProcessPayment(decimal amount, string currency)
    {
        if (currency != ""CNY"")
        {
            Console.WriteLine($""支付宝不支持 {currency}，仅支持人民币"");
            return false;
        }
        
        if (!ValidatePayment(amount))
        {
            Console.WriteLine(""支付验证失败"");
            return false;
        }
        
        _alipay.AlipayPay(amount);
        return true;
    }
    
    public string GetPaymentMethod() => ""支付宝"";
    
    public bool ValidatePayment(decimal amount)
    {
        return _alipay.CheckBalance(amount);
    }
}

// 微信支付适配器
public class WeChatPayAdapter : IPaymentProcessor
{
    private WeChatPayService _wechat = new WeChatPayService();
    
    public bool ProcessPayment(decimal amount, string currency)
    {
        if (currency != ""CNY"")
        {
            Console.WriteLine($""微信支付不支持 {currency}，仅支持人民币"");
            return false;
        }
        
        if (!ValidatePayment(amount))
        {
            Console.WriteLine(""支付验证失败"");
            return false;
        }
        
        _wechat.WeChatPay(amount);
        return true;
    }
    
    public string GetPaymentMethod() => ""微信支付"";
    
    public bool ValidatePayment(decimal amount)
    {
        return _wechat.VerifyAmount(amount);
    }
}

// 使用示例
var alipayAdapter = new AlipayAdapter();
alipayAdapter.ProcessPayment(100, ""CNY"");

var wechatAdapter = new WeChatPayAdapter();
wechatAdapter.ProcessPayment(200, ""CNY"");

// 统一的支付处理
void ProcessPayment(IPaymentProcessor processor, decimal amount, string currency)
{
    Console.WriteLine($""使用 {processor.GetPaymentMethod()} 处理支付"");
    processor.ProcessPayment(amount, currency);
}

ProcessPayment(new AlipayAdapter(), 150, ""CNY"");",
                    @"// 示例3: 数据格式适配器（统一数据读取接口）
public interface IDataReader 
{ 
    string Read();
    Dictionary<string, object> Parse();
    bool Validate();
}

// 不兼容的数据读取器
public class XmlReader
{
    private string _xmlData;
    
    public XmlReader(string xmlData)
    {
        _xmlData = xmlData;
    }
    
    public string ReadXml() 
    {
        Console.WriteLine(""读取XML数据..."");
        return _xmlData;
    }
    
    public Dictionary<string, string> ParseXml()
    {
        Console.WriteLine(""解析XML数据..."");
        return new Dictionary<string, string>
        {
            { ""name"", ""张三"" },
            { ""age"", ""25"" },
            { ""city"", ""北京"" }
        };
    }
}

public class JsonReader
{
    private string _jsonData;
    
    public JsonReader(string jsonData)
    {
        _jsonData = jsonData;
    }
    
    public string ReadJson() 
    {
        Console.WriteLine(""读取JSON数据..."");
        return _jsonData;
    }
    
    public Dictionary<string, object> ParseJson()
    {
        Console.WriteLine(""解析JSON数据..."");
        return new Dictionary<string, object>
        {
            { ""name"", ""李四"" },
            { ""age"", 30 },
            { ""city"", ""上海"" }
        };
    }
}

public class CsvReader
{
    private string _csvData;
    
    public CsvReader(string csvData)
    {
        _csvData = csvData;
    }
    
    public string ReadCsv()
    {
        Console.WriteLine(""读取CSV数据..."");
        return _csvData;
    }
    
    public List<Dictionary<string, string>> ParseCsv()
    {
        Console.WriteLine(""解析CSV数据..."");
        return new List<Dictionary<string, string>>
        {
            new Dictionary<string, string> { { ""name"", ""王五"" }, { ""age"", ""28"" } }
        };
    }
}

// XML适配器
public class XmlAdapter : IDataReader
{
    private XmlReader _xmlReader;
    
    public XmlAdapter(string xmlData)
    {
        _xmlReader = new XmlReader(xmlData);
    }
    
    public string Read()
    {
        return _xmlReader.ReadXml();
    }
    
    public Dictionary<string, object> Parse()
    {
        var xmlDict = _xmlReader.ParseXml();
        var result = new Dictionary<string, object>();
        foreach (var kvp in xmlDict)
        {
            result[kvp.Key] = kvp.Value;
        }
        return result;
    }
    
    public bool Validate()
    {
        var data = Read();
        return !string.IsNullOrEmpty(data) && data.Contains(""<"") && data.Contains("">"");
    }
}

// JSON适配器
public class JsonAdapter : IDataReader
{
    private JsonReader _jsonReader;
    
    public JsonAdapter(string jsonData)
    {
        _jsonReader = new JsonReader(jsonData);
    }
    
    public string Read()
    {
        return _jsonReader.ReadJson();
    }
    
    public Dictionary<string, object> Parse()
    {
        return _jsonReader.ParseJson();
    }
    
    public bool Validate()
    {
        var data = Read();
        char openBrace = '{';
        char openBracket = '[';
        bool hasBrace = data.Contains(openBrace);
        bool hasBracket = data.Contains(openBracket);
        return !string.IsNullOrEmpty(data) && (hasBrace || hasBracket);
    }
}

// CSV适配器
public class CsvAdapter : IDataReader
{
    private CsvReader _csvReader;
    
    public CsvAdapter(string csvData)
    {
        _csvReader = new CsvReader(csvData);
    }
    
    public string Read()
    {
        return _csvReader.ReadCsv();
    }
    
    public Dictionary<string, object> Parse()
    {
        var csvList = _csvReader.ParseCsv();
        var result = new Dictionary<string, object>();
        if (csvList.Count > 0)
        {
            foreach (var item in csvList[0])
            {
                result[item.Key] = item.Value;
            }
        }
        return result;
    }
    
    public bool Validate()
    {
        var data = Read();
        return !string.IsNullOrEmpty(data) && data.Contains("","");
    }
}

// 使用示例
var xmlAdapter = new XmlAdapter(""<user><name>张三</name></user>"");
if (xmlAdapter.Validate())
{
    var xmlData = xmlAdapter.Read();
    var parsed = xmlAdapter.Parse();
    var resultStr = string.Join("", "", parsed.Select(kvp => kvp.Key + ""="" + kvp.Value));
    Console.WriteLine(""解析结果: "" + resultStr);
}

var jsonAdapter = new JsonAdapter(""{""name"":""李四"",""age"":30}"");
if (jsonAdapter.Validate())
{
    var jsonData = jsonAdapter.Read();
    var parsed = jsonAdapter.Parse();
    var resultStr = string.Join("", "", parsed.Select(kvp => kvp.Key + ""="" + kvp.Value));
    Console.WriteLine(""解析结果: "" + resultStr);
}",
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Media Player Adapter
public interface IMediaPlayer { void Play(string audioType, string fileName); }
public interface IAdvancedMediaPlayer { void PlayVlc(string fileName); void PlayMp4(string fileName); }

public class VlcPlayer : IAdvancedMediaPlayer
{
    public void PlayVlc(string fileName) => Console.WriteLine($""Playing VLC file: {fileName}"");
    public void PlayMp4(string fileName) { }
}

public class MediaAdapter : IMediaPlayer
{
    private IAdvancedMediaPlayer _advancedPlayer;
    public MediaAdapter(string audioType) 
    {
        if (audioType.Equals(""vlc"")) _advancedPlayer = new VlcPlayer();
    }
    public void Play(string audioType, string fileName)
    {
        if (audioType.Equals(""vlc"")) _advancedPlayer.PlayVlc(fileName);
    }
}

public class AudioPlayer : IMediaPlayer
{
    private MediaAdapter _adapter;
    public void Play(string audioType, string fileName)
    {
        if (audioType.Equals(""mp3"")) Console.WriteLine($""Playing MP3: {fileName}"");
        else if (audioType.Equals(""vlc""))
        {
            _adapter = new MediaAdapter(audioType);
            _adapter.Play(audioType, fileName);
        }
    }
}",
                    @"// Example 2: Third-Party Payment Adapter
public interface IPaymentProcessor { void ProcessPayment(decimal amount); }

public class ThirdPartyPayment
{
    public void Pay(decimal amount) => Console.WriteLine($""Third-party payment: ${amount}"");
}

public class PaymentAdapter : IPaymentProcessor
{
    private ThirdPartyPayment _thirdParty = new ThirdPartyPayment();
    public void ProcessPayment(decimal amount) => _thirdParty.Pay(amount);
}",
                    @"// Example 3: Data Format Adapter
public interface IDataReader { string Read(); }
public class XmlReader { public string ReadXml() => ""XML Data""; }
public class JsonReader { public string ReadJson() => ""JSON Data""; }

public class XmlAdapter : IDataReader
{
    private XmlReader _xmlReader = new XmlReader();
    public string Read() => _xmlReader.ReadXml();
}

public class JsonAdapter : IDataReader
{
    private JsonReader _jsonReader = new JsonReader();
    public string Read() => _jsonReader.ReadJson();
}"
                }
            };
        }

        // 由于篇幅限制，以下模式使用简化但完整的实现
        // 每个模式都包含描述、功能、生活举例和基础代码示例框架
        
        private DesignPattern CreateBridgePattern()
        {
            return new DesignPattern
            {
                Id = "bridge", Name = "桥接模式", NameEn = "Bridge Pattern", Category = PatternCategory.Structural,
                Description = "桥接模式将抽象部分与实现部分分离，使它们可以独立变化。",
                DescriptionEn = "The Bridge pattern separates abstraction from implementation so they can vary independently.",
                Function = "1. 分离抽象和实现\n2. 提高可扩展性\n3. 隐藏实现细节",
                FunctionEn = "1. Separate abstraction from implementation\n2. Improve extensibility\n3. Hide implementation details",
                LifeExample = "就像遥控器和电视的关系。遥控器可以控制不同品牌的电视，可以更换电视而不需要更换遥控器。",
                LifeExampleEn = "Like remote control and TV. Remote can control different TV brands, you can change TV without changing remote.",
                Examples = new List<string>
                {
                    @"// 示例1: 图形绘制桥接（形状和颜色分离）
public interface IColor
{
    string Fill();
    string GetColorName();
}

public class RedColor : IColor
{
    public string Fill() => ""红色"";
    public string GetColorName() => ""Red"";
}

public class BlueColor : IColor
{
    public string Fill() => ""蓝色"";
    public string GetColorName() => ""Blue"";
}

public class GreenColor : IColor
{
    public string Fill() => ""绿色"";
    public string GetColorName() => ""Green"";
}

public abstract class Shape
{
    protected IColor _color;
    
    public Shape(IColor color)
    {
        _color = color;
    }
    
    public abstract void Draw();
    public abstract double GetArea();
}

public class Circle : Shape
{
    private double _radius;
    
    public Circle(IColor color, double radius) : base(color)
    {
        _radius = radius;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""绘制 {_color.Fill()} 圆形，半径: {_radius}"");
    }
    
    public override double GetArea()
    {
        return Math.PI * _radius * _radius;
    }
}

public class Rectangle : Shape
{
    private double _width;
    private double _height;
    
    public Rectangle(IColor color, double width, double height) : base(color)
    {
        _width = width;
        _height = height;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""绘制 {_color.Fill()} 矩形，宽: {_width}, 高: {_height}"");
    }
    
    public override double GetArea()
    {
        return _width * _height;
    }
}

public class Triangle : Shape
{
    private double _base;
    private double _height;
    
    public Triangle(IColor color, double baseLength, double height) : base(color)
    {
        _base = baseLength;
        _height = height;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""绘制 {_color.Fill()} 三角形，底: {_base}, 高: {_height}"");
    }
    
    public override double GetArea()
    {
        return 0.5 * _base * _height;
    }
}

// 使用示例
var redCircle = new Circle(new RedColor(), 5.0);
redCircle.Draw();
Console.WriteLine($""面积: {redCircle.GetArea():F2}"");

var blueRectangle = new Rectangle(new BlueColor(), 10, 8);
blueRectangle.Draw();
Console.WriteLine($""面积: {blueRectangle.GetArea():F2}"");

var greenTriangle = new Triangle(new GreenColor(), 6, 4);
greenTriangle.Draw();
Console.WriteLine($""面积: {greenTriangle.GetArea():F2}"");",
                    @"// 示例2: 设备控制桥接（遥控器和设备分离）
public interface IDevice
{
    void TurnOn();
    void TurnOff();
    void SetVolume(int volume);
    int GetVolume();
    bool IsOn { get; }
}

public class TV : IDevice
{
    private int _volume = 50;
    public bool IsOn { get; private set; }
    
    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine(""电视已打开"");
    }
    
    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine(""电视已关闭"");
    }
    
    public void SetVolume(int volume)
    {
        _volume = Math.Max(0, Math.Min(100, volume));
        Console.WriteLine($""电视音量设置为: {_volume}"");
    }
    
    public int GetVolume() => _volume;
}

public class Radio : IDevice
{
    private int _volume = 30;
    public bool IsOn { get; private set; }
    
    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine(""收音机已打开"");
    }
    
    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine(""收音机已关闭"");
    }
    
    public void SetVolume(int volume)
    {
        _volume = Math.Max(0, Math.Min(100, volume));
        Console.WriteLine($""收音机音量设置为: {_volume}"");
    }
    
    public int GetVolume() => _volume;
}

public abstract class RemoteControl
{
    protected IDevice _device;
    
    public RemoteControl(IDevice device)
    {
        _device = device;
    }
    
    public abstract void Power();
    public abstract void VolumeUp();
    public abstract void VolumeDown();
}

public class BasicRemote : RemoteControl
{
    public BasicRemote(IDevice device) : base(device) { }
    
    public override void Power()
    {
        if (_device.IsOn)
            _device.TurnOff();
        else
            _device.TurnOn();
    }
    
    public override void VolumeUp()
    {
        _device.SetVolume(_device.GetVolume() + 10);
    }
    
    public override void VolumeDown()
    {
        _device.SetVolume(_device.GetVolume() - 10);
    }
}

public class AdvancedRemote : RemoteControl
{
    public AdvancedRemote(IDevice device) : base(device) { }
    
    public override void Power()
    {
        if (_device.IsOn)
            _device.TurnOff();
        else
            _device.TurnOn();
    }
    
    public override void VolumeUp()
    {
        _device.SetVolume(_device.GetVolume() + 5);
    }
    
    public override void VolumeDown()
    {
        _device.SetVolume(_device.GetVolume() - 5);
    }
    
    public void Mute()
    {
        _device.SetVolume(0);
        Console.WriteLine(""设备已静音"");
    }
}

// 使用示例
var tv = new TV();
var basicRemote = new BasicRemote(tv);
basicRemote.Power();
basicRemote.VolumeUp();
basicRemote.VolumeUp();

var radio = new Radio();
var advancedRemote = new AdvancedRemote(radio);
advancedRemote.Power();
advancedRemote.VolumeUp();
advancedRemote.Mute();",
                    @"// 示例3: 消息发送桥接（消息类型和发送方式分离）
public interface IMessageSender
{
    void Send(string message, string recipient);
    bool IsAvailable();
}

public class EmailSender : IMessageSender
{
    public void Send(string message, string recipient)
    {
        Console.WriteLine($""发送邮件到 {recipient}"");
        Console.WriteLine($""内容: {message}"");
        Console.WriteLine(""状态: 已发送"");
    }
    
    public bool IsAvailable() => true;
}

public class SmsSender : IMessageSender
{
    public void Send(string message, string recipient)
    {
        Console.WriteLine($""发送短信到 {recipient}"");
        Console.WriteLine($""内容: {message}"");
        Console.WriteLine(""状态: 已发送"");
    }
    
    public bool IsAvailable() => true;
}

public class WeChatSender : IMessageSender
{
    public void Send(string message, string recipient)
    {
        Console.WriteLine($""发送微信消息到 {recipient}"");
        Console.WriteLine($""内容: {message}"");
        Console.WriteLine(""状态: 已发送"");
    }
    
    public bool IsAvailable() => true;
}

public abstract class Message
{
    protected IMessageSender _sender;
    protected string _subject;
    protected string _body;
    
    public Message(IMessageSender sender, string subject, string body)
    {
        _sender = sender;
        _subject = subject;
        _body = body;
    }
    
    public abstract void Send(string recipient);
    public abstract string FormatMessage();
}

public class TextMessage : Message
{
    public TextMessage(IMessageSender sender, string subject, string body) 
        : base(sender, subject, body) { }
    
    public override void Send(string recipient)
    {
        if (!_sender.IsAvailable())
        {
            Console.WriteLine(""发送器不可用"");
            return;
        }
        
        string formatted = FormatMessage();
        _sender.Send(formatted, recipient);
    }
    
    public override string FormatMessage()
    {
        return $""主题: {_subject}\n内容: {_body}"";
    }
}

public class HtmlMessage : Message
{
    public HtmlMessage(IMessageSender sender, string subject, string body) 
        : base(sender, subject, body) { }
    
    public override void Send(string recipient)
    {
        if (!_sender.IsAvailable())
        {
            Console.WriteLine(""发送器不可用"");
            return;
        }
        
        string formatted = FormatMessage();
        _sender.Send(formatted, recipient);
    }
    
    public override string FormatMessage()
    {
        return $""<html><head><title>{_subject}</title></head><body>{_body}</body></html>"";
    }
}

// 使用示例
var emailSender = new EmailSender();
var textMsg = new TextMessage(emailSender, ""通知"", ""这是一条文本消息"");
textMsg.Send(""user@example.com"");

var smsSender = new SmsSender();
var htmlMsg = new HtmlMessage(smsSender, ""报告"", ""这是一条HTML消息"");
htmlMsg.Send(""13800138000"");"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Shape Drawing Bridge (Shape and Color Separation)
public interface IColor
{
    string Fill();
    string GetColorName();
}

public class RedColor : IColor
{
    public string Fill() => ""Red"";
    public string GetColorName() => ""Red"";
}

public class BlueColor : IColor
{
    public string Fill() => ""Blue"";
    public string GetColorName() => ""Blue"";
}

public class GreenColor : IColor
{
    public string Fill() => ""Green"";
    public string GetColorName() => ""Green"";
}

public abstract class Shape
{
    protected IColor _color;
    
    public Shape(IColor color)
    {
        _color = color;
    }
    
    public abstract void Draw();
    public abstract double GetArea();
}

public class Circle : Shape
{
    private double _radius;
    
    public Circle(IColor color, double radius) : base(color)
    {
        _radius = radius;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""Drawing {_color.Fill()} circle, radius: {_radius}"");
    }
    
    public override double GetArea()
    {
        return Math.PI * _radius * _radius;
    }
}

public class Rectangle : Shape
{
    private double _width;
    private double _height;
    
    public Rectangle(IColor color, double width, double height) : base(color)
    {
        _width = width;
        _height = height;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""Drawing {_color.Fill()} rectangle, width: {_width}, height: {_height}"");
    }
    
    public override double GetArea()
    {
        return _width * _height;
    }
}

// Usage
var redCircle = new Circle(new RedColor(), 5.0);
redCircle.Draw();
Console.WriteLine($""Area: {redCircle.GetArea():F2}"");",
                    @"// Example 2: Device Control Bridge (Remote and Device Separation)
public interface IDevice
{
    void TurnOn();
    void TurnOff();
    void SetVolume(int volume);
    int GetVolume();
    bool IsOn { get; }
}

public class TV : IDevice
{
    private int _volume = 50;
    public bool IsOn { get; private set; }
    
    public void TurnOn()
    {
        IsOn = true;
        Console.WriteLine(""TV turned on"");
    }
    
    public void TurnOff()
    {
        IsOn = false;
        Console.WriteLine(""TV turned off"");
    }
    
    public void SetVolume(int volume)
    {
        _volume = Math.Max(0, Math.Min(100, volume));
        Console.WriteLine($""TV volume set to: {_volume}"");
    }
    
    public int GetVolume() => _volume;
}

public abstract class RemoteControl
{
    protected IDevice _device;
    
    public RemoteControl(IDevice device)
    {
        _device = device;
    }
    
    public abstract void Power();
    public abstract void VolumeUp();
    public abstract void VolumeDown();
}

public class BasicRemote : RemoteControl
{
    public BasicRemote(IDevice device) : base(device) { }
    
    public override void Power()
    {
        if (_device.IsOn)
            _device.TurnOff();
        else
            _device.TurnOn();
    }
    
    public override void VolumeUp()
    {
        _device.SetVolume(_device.GetVolume() + 10);
    }
    
    public override void VolumeDown()
    {
        _device.SetVolume(_device.GetVolume() - 10);
    }
}

// Usage
var tv = new TV();
var remote = new BasicRemote(tv);
remote.Power();
remote.VolumeUp();",
                    @"// Example 3: Message Sending Bridge (Message Type and Sender Separation)
public interface IMessageSender
{
    void Send(string message, string recipient);
    bool IsAvailable();
}

public class EmailSender : IMessageSender
{
    public void Send(string message, string recipient)
    {
        Console.WriteLine($""Sending email to {recipient}"");
        Console.WriteLine($""Content: {message}"");
    }
    
    public bool IsAvailable() => true;
}

public abstract class Message
{
    protected IMessageSender _sender;
    protected string _subject;
    protected string _body;
    
    public Message(IMessageSender sender, string subject, string body)
    {
        _sender = sender;
        _subject = subject;
        _body = body;
    }
    
    public abstract void Send(string recipient);
}

public class TextMessage : Message
{
    public TextMessage(IMessageSender sender, string subject, string body) 
        : base(sender, subject, body) { }
    
    public override void Send(string recipient)
    {
        string formatted = $""Subject: {_subject}\nContent: {_body}"";
        _sender.Send(formatted, recipient);
    }
}

// Usage
var emailSender = new EmailSender();
var msg = new TextMessage(emailSender, ""Notification"", ""This is a text message"");
msg.Send(""user@example.com"");"
                }
            };
        }

        private DesignPattern CreateCompositePattern()
        {
            return new DesignPattern
            {
                Id = "composite", Name = "组合模式", NameEn = "Composite Pattern", Category = PatternCategory.Structural,
                Description = "组合模式将对象组合成树形结构以表示'部分-整体'的层次结构。",
                DescriptionEn = "The Composite pattern composes objects into tree structures to represent part-whole hierarchies.",
                Function = "1. 统一处理单个对象和组合对象\n2. 简化客户端代码\n3. 易于添加新类型的组件",
                FunctionEn = "1. Treat individual and composite objects uniformly\n2. Simplify client code\n3. Easy to add new component types",
                LifeExample = "就像文件夹和文件的关系。文件夹可以包含文件或其他文件夹，可以对它们执行相同的操作。",
                LifeExampleEn = "Like folders and files. Folders can contain files or other folders, same operations apply to both.",
                Examples = new List<string>
                {
                    @"// 示例1: 文件系统组合（文件和文件夹）
public abstract class FileSystemComponent
{
    public string Name { get; set; } = string.Empty;
    
    public abstract void Display(string indent = """");
    public abstract long GetSize();
    public abstract int GetFileCount();
}

public class File : FileSystemComponent
{
    private long _size;
    
    public File(string name, long size)
    {
        Name = name;
        _size = size;
    }
    
    public override void Display(string indent = """")
    {
        Console.WriteLine($""{indent}文件: {Name} ({_size} 字节)"");
    }
    
    public override long GetSize() => _size;
    
    public override int GetFileCount() => 1;
}

public class Folder : FileSystemComponent
{
    private List<FileSystemComponent> _children = new List<FileSystemComponent>();
    
    public Folder(string name)
    {
        Name = name;
    }
    
    public void Add(FileSystemComponent component)
    {
        _children.Add(component);
    }
    
    public void Remove(FileSystemComponent component)
    {
        _children.Remove(component);
    }
    
    public override void Display(string indent = """")
    {
        Console.WriteLine($""{indent}文件夹: {Name} ({GetFileCount()} 个文件, {GetSize()} 字节)"");
        foreach (var child in _children)
        {
            child.Display(indent + ""  "");
        }
    }
    
    public override long GetSize()
    {
        return _children.Sum(child => child.GetSize());
    }
    
    public override int GetFileCount()
    {
        return _children.Sum(child => child.GetFileCount());
    }
}

// 使用示例
var root = new Folder(""根目录"");
var documents = new Folder(""文档"");
var images = new Folder(""图片"");

documents.Add(new File(""报告.txt"", 1024));
documents.Add(new File(""简历.pdf"", 2048));
images.Add(new File(""照片1.jpg"", 5120));
images.Add(new File(""照片2.jpg"", 6144));

root.Add(documents);
root.Add(images);
root.Add(new File(""readme.txt"", 256));

root.Display();
Console.WriteLine($""总大小: {root.GetSize()} 字节"");
Console.WriteLine($""总文件数: {root.GetFileCount()}"");",
                    @"// 示例2: 组织架构组合（员工和部门）
public abstract class OrganizationComponent
{
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    
    public abstract void Display(int depth = 0);
    public abstract int GetEmployeeCount();
    public abstract decimal GetTotalSalary();
}

public class Employee : OrganizationComponent
{
    private decimal _salary;
    
    public Employee(string name, string position, decimal salary)
    {
        Name = name;
        Position = position;
        _salary = salary;
    }
    
    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($""{indent}员工: {Name} - {Position} (薪资: {_salary:C})"");
    }
    
    public override int GetEmployeeCount() => 1;
    
    public override decimal GetTotalSalary() => _salary;
}

public class Department : OrganizationComponent
{
    private List<OrganizationComponent> _members = new List<OrganizationComponent>();
    
    public Department(string name)
    {
        Name = name;
    }
    
    public void Add(OrganizationComponent component)
    {
        _members.Add(component);
    }
    
    public void Remove(OrganizationComponent component)
    {
        _members.Remove(component);
    }
    
    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($""{indent}部门: {Name} ({GetEmployeeCount()} 人, 总薪资: {GetTotalSalary():C})"");
        foreach (var member in _members)
        {
            member.Display(depth + 1);
        }
    }
    
    public override int GetEmployeeCount()
    {
        return _members.Sum(m => m.GetEmployeeCount());
    }
    
    public override decimal GetTotalSalary()
    {
        return _members.Sum(m => m.GetTotalSalary());
    }
}

// 使用示例
var company = new Department(""公司"");
var techDept = new Department(""技术部"");
var salesDept = new Department(""销售部"");

techDept.Add(new Employee(""张三"", ""高级工程师"", 15000));
techDept.Add(new Employee(""李四"", ""工程师"", 12000));
salesDept.Add(new Employee(""王五"", ""销售经理"", 18000));
salesDept.Add(new Employee(""赵六"", ""销售代表"", 10000));

company.Add(techDept);
company.Add(salesDept);
company.Add(new Employee(""CEO"", ""首席执行官"", 50000));

company.Display();
Console.WriteLine($""公司总人数: {company.GetEmployeeCount()}"");
Console.WriteLine($""公司总薪资: {company.GetTotalSalary():C}"");",
                    @"// 示例3: 图形组合（简单图形和复合图形）
public class Rectangle
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
}

public abstract class Graphic
{
    public abstract void Draw();
    public abstract void Move(int x, int y);
    public abstract Rectangle GetBounds();
}

public class Line : Graphic
{
    private int _x1, _y1, _x2, _y2;
    
    public Line(int x1, int y1, int x2, int y2)
    {
        _x1 = x1; _y1 = y1;
        _x2 = x2; _y2 = y2;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""绘制线段: ({_x1}, {_y1}) -> ({_x2}, {_y2})"");
    }
    
    public override void Move(int x, int y)
    {
        _x1 += x; _y1 += y;
        _x2 += x; _y2 += y;
        Console.WriteLine($""线段已移动: ({_x1}, {_y1}) -> ({_x2}, {_y2})"");
    }
    
    public override Rectangle GetBounds()
    {
        int x = Math.Min(_x1, _x2);
        int y = Math.Min(_y1, _y2);
        int width = Math.Abs(_x2 - _x1);
        int height = Math.Abs(_y2 - _y1);
        return new Rectangle { X = x, Y = y, Width = width, Height = height };
    }
}

public class Text : Graphic
{
    private int _x, _y;
    private string _text;
    
    public Text(int x, int y, string text)
    {
        _x = x; _y = y;
        _text = text;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""绘制文本: ""{_text}"" 位置: ({_x}, {_y})"");
    }
    
    public override void Move(int x, int y)
    {
        _x += x; _y += y;
        Console.WriteLine($""文本已移动: ({_x}, {_y})"");
    }
    
    public override Rectangle GetBounds()
    {
        return new Rectangle { X = _x, Y = _y, Width = _text.Length * 10, Height = 20 };
    }
}

public class Picture : Graphic
{
    private List<Graphic> _children = new List<Graphic>();
    
    public void Add(Graphic graphic)
    {
        _children.Add(graphic);
    }
    
    public void Remove(Graphic graphic)
    {
        _children.Remove(graphic);
    }
    
    public override void Draw()
    {
        Console.WriteLine(""绘制复合图形:"");
        foreach (var child in _children)
        {
            child.Draw();
        }
    }
    
    public override void Move(int x, int y)
    {
        Console.WriteLine($""移动复合图形: ({x}, {y})"");
        foreach (var child in _children)
        {
            child.Move(x, y);
        }
    }
    
    public override Rectangle GetBounds()
    {
        if (_children.Count == 0)
            return new Rectangle { X = 0, Y = 0, Width = 0, Height = 0 };
        
        var first = _children[0].GetBounds();
        int minX = first.X, minY = first.Y;
        int maxX = first.X + first.Width, maxY = first.Y + first.Height;
        
        foreach (var child in _children.Skip(1))
        {
            var bounds = child.GetBounds();
            minX = Math.Min(minX, bounds.X);
            minY = Math.Min(minY, bounds.Y);
            maxX = Math.Max(maxX, bounds.X + bounds.Width);
            maxY = Math.Max(maxY, bounds.Y + bounds.Height);
        }
        
        return new Rectangle { X = minX, Y = minY, Width = maxX - minX, Height = maxY - minY };
    }
}

// 使用示例
var picture = new Picture();
picture.Add(new Line(0, 0, 100, 100));
picture.Add(new Text(50, 50, ""Hello""));
picture.Add(new Line(100, 0, 0, 100));

var subPicture = new Picture();
subPicture.Add(new Line(10, 10, 20, 20));
picture.Add(subPicture);

picture.Draw();
picture.Move(10, 10);"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: File System Composite (Files and Folders)
public abstract class FileSystemComponent
{
    public string Name { get; set; } = string.Empty;
    
    public abstract void Display(string indent = """");
    public abstract long GetSize();
    public abstract int GetFileCount();
}

public class File : FileSystemComponent
{
    private long _size;
    
    public File(string name, long size)
    {
        Name = name;
        _size = size;
    }
    
    public override void Display(string indent = """")
    {
        Console.WriteLine($""{indent}File: {Name} ({_size} bytes)"");
    }
    
    public override long GetSize() => _size;
    public override int GetFileCount() => 1;
}

public class Folder : FileSystemComponent
{
    private List<FileSystemComponent> _children = new List<FileSystemComponent>();
    
    public Folder(string name)
    {
        Name = name;
    }
    
    public void Add(FileSystemComponent component)
    {
        _children.Add(component);
    }
    
    public override void Display(string indent = """")
    {
        Console.WriteLine($""{indent}Folder: {Name} ({GetFileCount()} files, {GetSize()} bytes)"");
        foreach (var child in _children)
        {
            child.Display(indent + ""  "");
        }
    }
    
    public override long GetSize()
    {
        return _children.Sum(child => child.GetSize());
    }
    
    public override int GetFileCount()
    {
        return _children.Sum(child => child.GetFileCount());
    }
}

// Usage
var root = new Folder(""Root"");
var documents = new Folder(""Documents"");
documents.Add(new File(""report.txt"", 1024));
root.Add(documents);
root.Display();",
                    @"// Example 2: Organization Composite (Employees and Departments)
public abstract class OrganizationComponent
{
    public string Name { get; set; } = string.Empty;
    public abstract void Display(int depth = 0);
    public abstract int GetEmployeeCount();
}

public class Employee : OrganizationComponent
{
    private decimal _salary;
    
    public Employee(string name, decimal salary)
    {
        Name = name;
        _salary = salary;
    }
    
    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($""{indent}Employee: {Name} (Salary: {_salary:C})"");
    }
    
    public override int GetEmployeeCount() => 1;
}

public class Department : OrganizationComponent
{
    private List<OrganizationComponent> _members = new List<OrganizationComponent>();
    
    public Department(string name)
    {
        Name = name;
    }
    
    public void Add(OrganizationComponent component)
    {
        _members.Add(component);
    }
    
    public override void Display(int depth = 0)
    {
        string indent = new string(' ', depth * 2);
        Console.WriteLine($""{indent}Department: {Name} ({GetEmployeeCount()} employees)"");
        foreach (var member in _members)
        {
            member.Display(depth + 1);
        }
    }
    
    public override int GetEmployeeCount()
    {
        return _members.Sum(m => m.GetEmployeeCount());
    }
}

// Usage
var company = new Department(""Company"");
var dept = new Department(""IT"");
dept.Add(new Employee(""John"", 15000));
company.Add(dept);
company.Display();",
                    @"// Example 3: Graphic Composite (Simple and Composite Graphics)
public abstract class Graphic
{
    public abstract void Draw();
    public abstract void Move(int x, int y);
}

public class Line : Graphic
{
    private int _x1, _y1, _x2, _y2;
    
    public Line(int x1, int y1, int x2, int y2)
    {
        _x1 = x1; _y1 = y1; _x2 = x2; _y2 = y2;
    }
    
    public override void Draw()
    {
        Console.WriteLine($""Draw line: ({_x1}, {_y1}) -> ({_x2}, {_y2})"");
    }
    
    public override void Move(int x, int y)
    {
        _x1 += x; _y1 += y; _x2 += x; _y2 += y;
    }
}

public class Picture : Graphic
{
    private List<Graphic> _children = new List<Graphic>();
    
    public void Add(Graphic graphic)
    {
        _children.Add(graphic);
    }
    
    public override void Draw()
    {
        Console.WriteLine(""Draw composite:"");
        foreach (var child in _children)
        {
            child.Draw();
        }
    }
    
    public override void Move(int x, int y)
    {
        foreach (var child in _children)
        {
            child.Move(x, y);
        }
    }
}

// Usage
var picture = new Picture();
picture.Add(new Line(0, 0, 100, 100));
picture.Draw();"
                }
            };
        }

        private DesignPattern CreateDecoratorPattern()
        {
            return new DesignPattern
            {
                Id = "decorator", Name = "装饰模式", NameEn = "Decorator Pattern", Category = PatternCategory.Structural,
                Description = "装饰模式动态地给一个对象添加一些额外的职责。",
                DescriptionEn = "The Decorator pattern attaches additional responsibilities to an object dynamically.",
                Function = "1. 动态添加功能\n2. 比继承更灵活\n3. 避免类爆炸",
                FunctionEn = "1. Add functionality dynamically\n2. More flexible than inheritance\n3. Avoid class explosion",
                LifeExample = "就像给咖啡加调料。可以动态地加糖、加奶、加巧克力，而不需要为每种组合创建新类。",
                LifeExampleEn = "Like adding condiments to coffee. Dynamically add sugar, milk, chocolate without creating new classes for each combination.",
                Examples = new List<string>
                {
                    @"// 示例1: 咖啡装饰器（动态添加调料）
public abstract class Beverage
{
    public string Description { get; protected set; } = string.Empty;
    public abstract decimal Cost();
    public virtual string GetDescription() => Description;
}

public class Espresso : Beverage
{
    public Espresso()
    {
        Description = ""浓缩咖啡"";
    }
    
    public override decimal Cost() => 1.99m;
}

public class HouseBlend : Beverage
{
    public HouseBlend()
    {
        Description = ""混合咖啡"";
    }
    
    public override decimal Cost() => 0.89m;
}

public abstract class CondimentDecorator : Beverage
{
    protected Beverage _beverage;
    
    public CondimentDecorator(Beverage beverage)
    {
        _beverage = beverage;
    }
    
    public override abstract string GetDescription();
}

public class Milk : CondimentDecorator
{
    public Milk(Beverage beverage) : base(beverage) { }
    
    public override string GetDescription()
    {
        return _beverage.GetDescription() + "", 牛奶"";
    }
    
    public override decimal Cost()
    {
        return _beverage.Cost() + 0.10m;
    }
}

public class Mocha : CondimentDecorator
{
    public Mocha(Beverage beverage) : base(beverage) { }
    
    public override string GetDescription()
    {
        return _beverage.GetDescription() + "", 摩卡"";
    }
    
    public override decimal Cost()
    {
        return _beverage.Cost() + 0.20m;
    }
}

public class Whip : CondimentDecorator
{
    public Whip(Beverage beverage) : base(beverage) { }
    
    public override string GetDescription()
    {
        return _beverage.GetDescription() + "", 奶油"";
    }
    
    public override decimal Cost()
    {
        return _beverage.Cost() + 0.15m;
    }
}

// 使用示例
Beverage beverage1 = new Espresso();
Console.WriteLine($""{beverage1.GetDescription()} ${beverage1.Cost()}"");
beverage1 = new Mocha(beverage1);
beverage1 = new Mocha(beverage1);
beverage1 = new Whip(beverage1);
Console.WriteLine($""{beverage1.GetDescription()} ${beverage1.Cost()}"");

Beverage beverage2 = new HouseBlend();
beverage2 = new Milk(beverage2);
beverage2 = new Mocha(beverage2);
beverage2 = new Whip(beverage2);
Console.WriteLine($""{beverage2.GetDescription()} ${beverage2.Cost()}"");",
                    @"// 示例2: 文本装饰器（动态添加格式）
public abstract class TextComponent
{
    public abstract string GetText();
    public abstract int GetLength();
}

public class PlainText : TextComponent
{
    private string _text;
    
    public PlainText(string text)
    {
        _text = text;
    }
    
    public override string GetText() => _text;
    public override int GetLength() => _text.Length;
}

public abstract class TextDecorator : TextComponent
{
    protected TextComponent _component;
    
    public TextDecorator(TextComponent component)
    {
        _component = component;
    }
}

public class BoldDecorator : TextDecorator
{
    public BoldDecorator(TextComponent component) : base(component) { }
    
    public override string GetText()
    {
        return ""<b>"" + _component.GetText() + ""</b>"";
    }
    
    public override int GetLength() => _component.GetLength();
}

public class ItalicDecorator : TextDecorator
{
    public ItalicDecorator(TextComponent component) : base(component) { }
    
    public override string GetText()
    {
        return ""<i>"" + _component.GetText() + ""</i>"";
    }
    
    public override int GetLength() => _component.GetLength();
}

public class UnderlineDecorator : TextDecorator
{
    public UnderlineDecorator(TextComponent component) : base(component) { }
    
    public override string GetText()
    {
        return ""<u>"" + _component.GetText() + ""</u>"";
    }
    
    public override int GetLength() => _component.GetLength();
}

// 使用示例
TextComponent text = new PlainText(""Hello World"");
Console.WriteLine(text.GetText());

text = new BoldDecorator(text);
Console.WriteLine(text.GetText());

text = new ItalicDecorator(new BoldDecorator(new PlainText(""Hello"")));
Console.WriteLine(text.GetText());

text = new UnderlineDecorator(new ItalicDecorator(new PlainText(""World"")));
Console.WriteLine(text.GetText());",
                    @"// 示例3: 数据流装饰器（动态添加功能）
public abstract class DataStream
{
    public abstract void Write(string data);
    public abstract string Read();
}

public class FileStream : DataStream
{
    private string _content = string.Empty;
    
    public override void Write(string data)
    {
        _content = data;
        Console.WriteLine($""写入文件: {data}"");
    }
    
    public override string Read()
    {
        Console.WriteLine($""读取文件: {_content}"");
        return _content;
    }
}

public abstract class StreamDecorator : DataStream
{
    protected DataStream _stream;
    
    public StreamDecorator(DataStream stream)
    {
        _stream = stream;
    }
}

public class CompressionDecorator : StreamDecorator
{
    public CompressionDecorator(DataStream stream) : base(stream) { }
    
    public override void Write(string data)
    {
        string compressed = ""[压缩]"" + data + ""[压缩]"";
        Console.WriteLine($""压缩数据: {compressed}"");
        _stream.Write(compressed);
    }
    
    public override string Read()
    {
        string data = _stream.Read();
        if (data.StartsWith(""[压缩]"") && data.EndsWith(""[压缩]""))
        {
            data = data.Substring(3, data.Length - 6);
            Console.WriteLine($""解压数据: {data}"");
        }
        return data;
    }
}

public class EncryptionDecorator : StreamDecorator
{
    public EncryptionDecorator(DataStream stream) : base(stream) { }
    
    public override void Write(string data)
    {
        string encrypted = ""[加密]"" + data + ""[加密]"";
        Console.WriteLine($""加密数据: {encrypted}"");
        _stream.Write(encrypted);
    }
    
    public override string Read()
    {
        string data = _stream.Read();
        if (data.StartsWith(""[加密]"") && data.EndsWith(""[加密]""))
        {
            data = data.Substring(3, data.Length - 6);
            Console.WriteLine($""解密数据: {data}"");
        }
        return data;
    }
}

// 使用示例
DataStream stream = new FileStream();
stream.Write(""Hello"");

stream = new CompressionDecorator(stream);
stream.Write(""World"");

stream = new EncryptionDecorator(new CompressionDecorator(new FileStream()));
stream.Write(""Secret Data"");
string result = stream.Read();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Coffee Decorator (Dynamic Condiments)
public abstract class Beverage
{
    public string Description { get; protected set; } = string.Empty;
    public abstract decimal Cost();
    public virtual string GetDescription() => Description;
}

public class Espresso : Beverage
{
    public Espresso()
    {
        Description = ""Espresso"";
    }
    
    public override decimal Cost() => 1.99m;
}

public abstract class CondimentDecorator : Beverage
{
    protected Beverage _beverage;
    
    public CondimentDecorator(Beverage beverage)
    {
        _beverage = beverage;
    }
    
    public override abstract string GetDescription();
}

public class Milk : CondimentDecorator
{
    public Milk(Beverage beverage) : base(beverage) { }
    
    public override string GetDescription()
    {
        return _beverage.GetDescription() + "", Milk"";
    }
    
    public override decimal Cost()
    {
        return _beverage.Cost() + 0.10m;
    }
}

public class Mocha : CondimentDecorator
{
    public Mocha(Beverage beverage) : base(beverage) { }
    
    public override string GetDescription()
    {
        return _beverage.GetDescription() + "", Mocha"";
    }
    
    public override decimal Cost()
    {
        return _beverage.Cost() + 0.20m;
    }
}

// Usage
Beverage beverage = new Espresso();
beverage = new Mocha(beverage);
beverage = new Mocha(beverage);
Console.WriteLine($""{beverage.GetDescription()} ${beverage.Cost()}"");",
                    @"// Example 2: Text Decorator (Dynamic Formatting)
public abstract class TextComponent
{
    public abstract string GetText();
}

public class PlainText : TextComponent
{
    private string _text;
    
    public PlainText(string text)
    {
        _text = text;
    }
    
    public override string GetText() => _text;
}

public abstract class TextDecorator : TextComponent
{
    protected TextComponent _component;
    
    public TextDecorator(TextComponent component)
    {
        _component = component;
    }
}

public class BoldDecorator : TextDecorator
{
    public BoldDecorator(TextComponent component) : base(component) { }
    
    public override string GetText()
    {
        return ""<b>"" + _component.GetText() + ""</b>"";
    }
}

// Usage
TextComponent text = new BoldDecorator(new PlainText(""Hello""));
Console.WriteLine(text.GetText());",
                    @"// Example 3: Stream Decorator (Dynamic Features)
public abstract class DataStream
{
    public abstract void Write(string data);
}

public class FileStream : DataStream
{
    public override void Write(string data)
    {
        Console.WriteLine($""Write to file: {data}"");
    }
}

public abstract class StreamDecorator : DataStream
{
    protected DataStream _stream;
    
    public StreamDecorator(DataStream stream)
    {
        _stream = stream;
    }
}

public class CompressionDecorator : StreamDecorator
{
    public CompressionDecorator(DataStream stream) : base(stream) { }
    
    public override void Write(string data)
    {
        string compressed = ""[Compressed]"" + data;
        _stream.Write(compressed);
    }
}

// Usage
DataStream stream = new CompressionDecorator(new FileStream());
stream.Write(""Data"");"
                }
            };
        }

        private DesignPattern CreateFacadePattern()
        {
            return new DesignPattern
            {
                Id = "facade", Name = "外观模式", NameEn = "Facade Pattern", Category = PatternCategory.Structural,
                Description = "外观模式为子系统中的一组接口提供一个统一的接口。",
                DescriptionEn = "The Facade pattern provides a unified interface to a set of interfaces in a subsystem.",
                Function = "1. 简化子系统接口\n2. 降低耦合度\n3. 提供统一入口",
                FunctionEn = "1. Simplify subsystem interface\n2. Reduce coupling\n3. Provide unified entry point",
                LifeExample = "就像酒店的前台。客人通过前台统一接口，前台协调各个部门服务。",
                LifeExampleEn = "Like hotel front desk. Guests use front desk as unified interface, which coordinates all departments.",
                Examples = new List<string>
                {
                    @"// 示例1: 家庭影院外观（统一控制多个子系统）
public class Amplifier
{
    public void On() => Console.WriteLine(""功放已打开"");
    public void SetVolume(int level) => Console.WriteLine($""音量设置为: {level}"");
    public void Off() => Console.WriteLine(""功放已关闭"");
}

public class DvdPlayer
{
    public void On() => Console.WriteLine(""DVD播放器已打开"");
    public void Play(string movie) => Console.WriteLine($""播放电影: {movie}"");
    public void Stop() => Console.WriteLine(""停止播放"");
    public void Off() => Console.WriteLine(""DVD播放器已关闭"");
}

public class Projector
{
    public void On() => Console.WriteLine(""投影仪已打开"");
    public void SetInput(string input) => Console.WriteLine($""输入源: {input}"");
    public void Off() => Console.WriteLine(""投影仪已关闭"");
}

public class TheaterLights
{
    public void Dim(int level) => Console.WriteLine($""灯光调暗至: {level}%"");
    public void On() => Console.WriteLine(""灯光已打开"");
}

public class HomeTheaterFacade
{
    private Amplifier _amp;
    private DvdPlayer _dvd;
    private Projector _projector;
    private TheaterLights _lights;
    
    public HomeTheaterFacade(Amplifier amp, DvdPlayer dvd, Projector projector, TheaterLights lights)
    {
        _amp = amp;
        _dvd = dvd;
        _projector = projector;
        _lights = lights;
    }
    
    public void WatchMovie(string movie)
    {
        Console.WriteLine(""=== 准备观看电影 === "");
        _lights.Dim(10);
        _projector.On();
        _projector.SetInput(""DVD"");
        _amp.On();
        _amp.SetVolume(5);
        _dvd.On();
        _dvd.Play(movie);
        Console.WriteLine(""================== "");
    }
    
    public void EndMovie()
    {
        Console.WriteLine(""=== 结束观看电影 === "");
        _dvd.Stop();
        _dvd.Off();
        _amp.Off();
        _projector.Off();
        _lights.On();
        Console.WriteLine(""================== "");
    }
}

// 使用示例
var amp = new Amplifier();
var dvd = new DvdPlayer();
var projector = new Projector();
var lights = new TheaterLights();

var homeTheater = new HomeTheaterFacade(amp, dvd, projector, lights);
homeTheater.WatchMovie(""复仇者联盟"");
homeTheater.EndMovie();",
                    @"// 示例2: 计算机启动外观（简化启动流程）
public class CPU
{
    public void Start() => Console.WriteLine(""CPU启动"");
    public void Execute() => Console.WriteLine(""CPU执行指令"");
}

public class Memory
{
    public void Load() => Console.WriteLine(""内存加载"");
    public void Check() => Console.WriteLine(""内存检查完成"");
}

public class HardDrive
{
    public void Read() => Console.WriteLine(""硬盘读取"");
    public void Boot() => Console.WriteLine(""从硬盘启动"");
}

public class ComputerFacade
{
    private CPU _cpu;
    private Memory _memory;
    private HardDrive _hardDrive;
    
    public ComputerFacade()
    {
        _cpu = new CPU();
        _memory = new Memory();
        _hardDrive = new HardDrive();
    }
    
    public void StartComputer()
    {
        Console.WriteLine(""=== 启动计算机 === "");
        _cpu.Start();
        _memory.Load();
        _memory.Check();
        _hardDrive.Read();
        _hardDrive.Boot();
        _cpu.Execute();
        Console.WriteLine(""计算机启动完成"");
        Console.WriteLine(""================== "");
    }
    
    public void ShutdownComputer()
    {
        Console.WriteLine(""=== 关闭计算机 === "");
        Console.WriteLine(""保存数据..."");
        Console.WriteLine(""关闭所有程序..."");
        Console.WriteLine(""计算机已关闭"");
        Console.WriteLine(""================== "");
    }
}

// 使用示例
var computer = new ComputerFacade();
computer.StartComputer();
computer.ShutdownComputer();",
                    @"// 示例3: 订单处理外观（统一订单处理流程）
public class InventoryService
{
    public bool CheckStock(string productId, int quantity)
    {
        Console.WriteLine($""检查库存: {productId}, 数量: {quantity}"");
        return true; // 假设有库存
    }
    
    public void ReserveStock(string productId, int quantity)
    {
        Console.WriteLine($""预留库存: {productId}, 数量: {quantity}"");
    }
}

public class PaymentService
{
    public bool ProcessPayment(decimal amount, string paymentMethod)
    {
        Console.WriteLine($""处理支付: {amount} 元, 方式: {paymentMethod}"");
        return true; // 假设支付成功
    }
}

public class ShippingService
{
    public void CreateShipment(string orderId, string address)
    {
        Console.WriteLine($""创建配送: 订单 {orderId}, 地址: {address}"");
    }
    
    public void TrackShipment(string orderId)
    {
        Console.WriteLine($""跟踪配送: 订单 {orderId}"");
    }
}

public class OrderFacade
{
    private InventoryService _inventory;
    private PaymentService _payment;
    private ShippingService _shipping;
    
    public OrderFacade()
    {
        _inventory = new InventoryService();
        _payment = new PaymentService();
        _shipping = new ShippingService();
    }
    
    public bool PlaceOrder(string orderId, string productId, int quantity, decimal amount, string address, string paymentMethod)
    {
        Console.WriteLine($""=== 处理订单: {orderId} === "");
        
        // 检查库存
        if (!_inventory.CheckStock(productId, quantity))
        {
            Console.WriteLine(""库存不足，订单失败"");
            return false;
        }
        
        // 预留库存
        _inventory.ReserveStock(productId, quantity);
        
        // 处理支付
        if (!_payment.ProcessPayment(amount, paymentMethod))
        {
            Console.WriteLine(""支付失败，订单取消"");
            return false;
        }
        
        // 创建配送
        _shipping.CreateShipment(orderId, address);
        
        Console.WriteLine(""订单处理成功"");
        Console.WriteLine(""================== "");
        return true;
    }
    
    public void TrackOrder(string orderId)
    {
        Console.WriteLine($""=== 跟踪订单: {orderId} === "");
        _shipping.TrackShipment(orderId);
        Console.WriteLine(""================== "");
    }
}

// 使用示例
var orderFacade = new OrderFacade();
orderFacade.PlaceOrder(""ORD001"", ""PROD001"", 2, 199.99m, ""北京市朝阳区"", ""支付宝"");
orderFacade.TrackOrder(""ORD001"");"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Home Theater Facade (Unified Control)
public class Amplifier
{
    public void On() => Console.WriteLine(""Amplifier on"");
    public void SetVolume(int level) => Console.WriteLine($""Volume: {level}"");
}

public class DvdPlayer
{
    public void On() => Console.WriteLine(""DVD Player on"");
    public void Play(string movie) => Console.WriteLine($""Playing: {movie}"");
}

public class HomeTheaterFacade
{
    private Amplifier _amp;
    private DvdPlayer _dvd;
    
    public HomeTheaterFacade(Amplifier amp, DvdPlayer dvd)
    {
        _amp = amp;
        _dvd = dvd;
    }
    
    public void WatchMovie(string movie)
    {
        _amp.On();
        _amp.SetVolume(5);
        _dvd.On();
        _dvd.Play(movie);
    }
}

// Usage
var facade = new HomeTheaterFacade(new Amplifier(), new DvdPlayer());
facade.WatchMovie(""Avengers"");",
                    @"// Example 2: Computer Facade (Simplified Startup)
public class CPU
{
    public void Start() => Console.WriteLine(""CPU started"");
}

public class Memory
{
    public void Load() => Console.WriteLine(""Memory loaded"");
}

public class ComputerFacade
{
    private CPU _cpu;
    private Memory _memory;
    
    public ComputerFacade()
    {
        _cpu = new CPU();
        _memory = new Memory();
    }
    
    public void StartComputer()
    {
        _cpu.Start();
        _memory.Load();
        Console.WriteLine(""Computer started"");
    }
}

// Usage
var computer = new ComputerFacade();
computer.StartComputer();",
                    @"// Example 3: Order Facade (Unified Order Processing)
public class InventoryService
{
    public bool CheckStock(string productId) => true;
}

public class PaymentService
{
    public bool ProcessPayment(decimal amount) => true;
}

public class OrderFacade
{
    private InventoryService _inventory;
    private PaymentService _payment;
    
    public OrderFacade()
    {
        _inventory = new InventoryService();
        _payment = new PaymentService();
    }
    
    public bool PlaceOrder(string productId, decimal amount)
    {
        if (!_inventory.CheckStock(productId))
            return false;
        return _payment.ProcessPayment(amount);
    }
}

// Usage
var orderFacade = new OrderFacade();
orderFacade.PlaceOrder(""PROD001"", 99.99m);"
                }
            };
        }

        private DesignPattern CreateFlyweightPattern()
        {
            return new DesignPattern
            {
                Id = "flyweight", Name = "享元模式", NameEn = "Flyweight Pattern", Category = PatternCategory.Structural,
                Description = "享元模式运用共享技术有效地支持大量细粒度的对象。",
                DescriptionEn = "The Flyweight pattern uses sharing to support large numbers of fine-grained objects efficiently.",
                Function = "1. 减少内存使用\n2. 共享内在状态\n3. 提高性能",
                FunctionEn = "1. Reduce memory usage\n2. Share intrinsic state\n3. Improve performance",
                LifeExample = "就像字处理软件中的字符。字符的内在属性（字体、大小）是共享的，只有位置不同。",
                LifeExampleEn = "Like characters in word processor. Intrinsic properties (font, size) are shared, only positions differ.",
                Examples = new List<string>
                {
                    @"// 示例1: 字符享元（共享字符属性）
public class Character
{
    public char Symbol { get; set; }
    public string Font { get; set; } = string.Empty;
    public int Size { get; set; }
    
    public void Display(int x, int y)
    {
        Console.WriteLine($""字符 '{Symbol}' 在位置 ({x}, {y}), 字体: {Font}, 大小: {Size}"");
    }
}

public class CharacterFactory
{
    private Dictionary<string, Character> _characters = new Dictionary<string, Character>();
    
    public Character GetCharacter(char symbol, string font, int size)
    {
        string key = $""{symbol}_{font}_{size}"";
        
        if (!_characters.ContainsKey(key))
        {
            _characters[key] = new Character
            {
                Symbol = symbol,
                Font = font,
                Size = size
            };
            Console.WriteLine($""创建新字符: {key}"");
        }
        else
        {
            Console.WriteLine($""复用字符: {key}"");
        }
        
        return _characters[key];
    }
    
    public int GetCharacterCount() => _characters.Count;
}

// 使用示例
var factory = new CharacterFactory();
var char1 = factory.GetCharacter('A', ""Arial"", 12);
char1.Display(0, 0);

var char2 = factory.GetCharacter('A', ""Arial"", 12); // 复用
char2.Display(10, 0);

var char3 = factory.GetCharacter('B', ""Arial"", 12); // 新字符
char3.Display(20, 0);

Console.WriteLine($""总字符对象数: {factory.GetCharacterCount()}"");",
                    @"// 示例2: 树节点享元（共享树类型）
public class TreeType
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    public string Texture { get; set; } = string.Empty;
    
    public TreeType(string name, string color, string texture)
    {
        Name = name;
        Color = color;
        Texture = texture;
    }
    
    public void Draw(int x, int y)
    {
        Console.WriteLine($""绘制 {Name} 树在 ({x}, {y}), 颜色: {Color}, 纹理: {Texture}"");
    }
}

public class Tree
{
    private TreeType _type;
    private int _x;
    private int _y;
    
    public Tree(TreeType type, int x, int y)
    {
        _type = type;
        _x = x;
        _y = y;
    }
    
    public void Draw()
    {
        _type.Draw(_x, _y);
    }
}

public class TreeFactory
{
    private Dictionary<string, TreeType> _treeTypes = new Dictionary<string, TreeType>();
    
    public TreeType GetTreeType(string name, string color, string texture)
    {
        string key = $""{name}_{color}_{texture}"";
        
        if (!_treeTypes.ContainsKey(key))
        {
            _treeTypes[key] = new TreeType(name, color, texture);
            Console.WriteLine($""创建新树类型: {key}"");
        }
        else
        {
            Console.WriteLine($""复用树类型: {key}"");
        }
        
        return _treeTypes[key];
    }
    
    public int GetTypeCount() => _treeTypes.Count;
}

// 使用示例
var factory = new TreeFactory();
var type1 = factory.GetTreeType(""松树"", ""绿色"", ""粗糙"");
var tree1 = new Tree(type1, 10, 20);
tree1.Draw();

var type2 = factory.GetTreeType(""松树"", ""绿色"", ""粗糙""); // 复用
var tree2 = new Tree(type2, 30, 40);
tree2.Draw();

Console.WriteLine($""总树类型数: {factory.GetTypeCount()}"");",
                    @"// 示例3: 图标享元（共享图标数据）
public class Icon
{
    public string Name { get; set; } = string.Empty;
    public byte[] ImageData { get; set; } = Array.Empty<byte>();
    
    public Icon(string name)
    {
        Name = name;
        ImageData = new byte[1024]; // 模拟图标数据
        Console.WriteLine($""加载图标: {name} ({ImageData.Length} 字节)"");
    }
    
    public void Render(int x, int y)
    {
        Console.WriteLine($""渲染图标 '{Name}' 在位置 ({x}, {y})"");
    }
}

public class IconFactory
{
    private Dictionary<string, Icon> _icons = new Dictionary<string, Icon>();
    
    public Icon GetIcon(string name)
    {
        if (!_icons.ContainsKey(name))
        {
            _icons[name] = new Icon(name);
        }
        else
        {
            Console.WriteLine($""复用图标: {name}"");
        }
        
        return _icons[name];
    }
    
    public int GetIconCount() => _icons.Count;
}

public class Button
{
    private Icon _icon;
    private int _x;
    private int _y;
    private string _label;
    
    public Button(Icon icon, int x, int y, string label)
    {
        _icon = icon;
        _x = x;
        _y = y;
        _label = label;
    }
    
    public void Draw()
    {
        _icon.Render(_x, _y);
        Console.WriteLine($""按钮标签: {_label}"");
    }
}

// 使用示例
var iconFactory = new IconFactory();
var saveIcon = iconFactory.GetIcon(""保存"");
var button1 = new Button(saveIcon, 10, 10, ""保存文件"");
button1.Draw();

var button2 = new Button(iconFactory.GetIcon(""保存""), 10, 50, ""保存项目""); // 复用图标
button2.Draw();

var button3 = new Button(iconFactory.GetIcon(""打开""), 10, 90, ""打开文件""); // 新图标
button3.Draw();

Console.WriteLine($""总图标数: {iconFactory.GetIconCount()}"");"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Character Flyweight (Shared Character Properties)
public class Character
{
    public char Symbol { get; set; }
    public string Font { get; set; } = string.Empty;
    public int Size { get; set; }
    
    public void Display(int x, int y)
    {
        Console.WriteLine($""Character '{Symbol}' at ({x}, {y}), Font: {Font}, Size: {Size}"");
    }
}

public class CharacterFactory
{
    private Dictionary<string, Character> _characters = new Dictionary<string, Character>();
    
    public Character GetCharacter(char symbol, string font, int size)
    {
        string key = $""{symbol}_{font}_{size}"";
        
        if (!_characters.ContainsKey(key))
        {
            _characters[key] = new Character { Symbol = symbol, Font = font, Size = size };
        }
        
        return _characters[key];
    }
}

// Usage
var factory = new CharacterFactory();
var char1 = factory.GetCharacter('A', ""Arial"", 12);
char1.Display(0, 0);",
                    @"// Example 2: Tree Flyweight (Shared Tree Types)
public class TreeType
{
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = string.Empty;
    
    public TreeType(string name, string color)
    {
        Name = name;
        Color = color;
    }
    
    public void Draw(int x, int y)
    {
        Console.WriteLine($""Draw {Name} tree at ({x}, {y}), Color: {Color}"");
    }
}

public class TreeFactory
{
    private Dictionary<string, TreeType> _treeTypes = new Dictionary<string, TreeType>();
    
    public TreeType GetTreeType(string name, string color)
    {
        string key = $""{name}_{color}"";
        
        if (!_treeTypes.ContainsKey(key))
        {
            _treeTypes[key] = new TreeType(name, color);
        }
        
        return _treeTypes[key];
    }
}

// Usage
var factory = new TreeFactory();
var type = factory.GetTreeType(""Pine"", ""Green"");
type.Draw(10, 20);",
                    @"// Example 3: Icon Flyweight (Shared Icon Data)
public class Icon
{
    public string Name { get; set; } = string.Empty;
    
    public Icon(string name)
    {
        Name = name;
    }
    
    public void Render(int x, int y)
    {
        Console.WriteLine($""Render icon '{Name}' at ({x}, {y})"");
    }
}

public class IconFactory
{
    private Dictionary<string, Icon> _icons = new Dictionary<string, Icon>();
    
    public Icon GetIcon(string name)
    {
        if (!_icons.ContainsKey(name))
        {
            _icons[name] = new Icon(name);
        }
        return _icons[name];
    }
}

// Usage
var factory = new IconFactory();
var icon = factory.GetIcon(""Save"");
icon.Render(10, 10);"
                }
            };
        }

        private DesignPattern CreateProxyPattern()
        {
            return new DesignPattern
            {
                Id = "proxy", Name = "代理模式", NameEn = "Proxy Pattern", Category = PatternCategory.Structural,
                Description = "代理模式为其他对象提供一种代理以控制对这个对象的访问。",
                DescriptionEn = "The Proxy pattern provides a surrogate or placeholder for another object to control access to it.",
                Function = "1. 控制对象访问\n2. 延迟加载\n3. 添加额外功能",
                FunctionEn = "1. Control object access\n2. Lazy loading\n3. Add extra functionality",
                LifeExample = "就像明星的经纪人。通过经纪人联系明星，经纪人会过滤请求、安排时间。",
                LifeExampleEn = "Like celebrity agent. Contact celebrity through agent, who filters requests and schedules time.",
                Examples = new List<string>
                {
                    @"// 示例1: 图片代理（延迟加载）
public interface IImage
{
    void Display();
}

public class RealImage : IImage
{
    private string _fileName;
    
    public RealImage(string fileName)
    {
        _fileName = fileName;
        LoadFromDisk();
    }
    
    private void LoadFromDisk()
    {
        Console.WriteLine($""从磁盘加载图片: {_fileName}"");
    }
    
    public void Display()
    {
        Console.WriteLine($""显示图片: {_fileName}"");
    }
}

public class ProxyImage : IImage
{
    private RealImage? _realImage;
    private string _fileName;
    
    public ProxyImage(string fileName)
    {
        _fileName = fileName;
    }
    
    public void Display()
    {
        if (_realImage == null)
        {
            _realImage = new RealImage(_fileName);
        }
        _realImage.Display();
    }
}

// 使用示例
IImage image = new ProxyImage(""photo.jpg"");
Console.WriteLine(""图片对象已创建，但未加载"");
image.Display(); // 此时才加载
image.Display(); // 直接显示，不再加载",
                    @"// 示例2: 访问控制代理（权限验证）
public interface ISensitiveData
{
    void Access();
}

public class SensitiveData : ISensitiveData
{
    public void Access()
    {
        Console.WriteLine(""访问敏感数据..."");
        Console.WriteLine(""数据内容: 机密信息"");
    }
}

public class AccessControlProxy : ISensitiveData
{
    private SensitiveData? _sensitiveData;
    private string _userRole;
    
    public AccessControlProxy(string userRole)
    {
        _userRole = userRole;
    }
    
    public void Access()
    {
        if (CheckAccess())
        {
            if (_sensitiveData == null)
            {
                _sensitiveData = new SensitiveData();
            }
            _sensitiveData.Access();
        }
        else
        {
            Console.WriteLine($""拒绝访问: 用户角色 '{_userRole}' 无权访问敏感数据"");
        }
    }
    
    private bool CheckAccess()
    {
        return _userRole == ""Admin"" || _userRole == ""Manager"";
    }
}

// 使用示例
ISensitiveData data1 = new AccessControlProxy(""Admin"");
data1.Access();

ISensitiveData data2 = new AccessControlProxy(""User"");
data2.Access();",
                    @"// 示例3: 缓存代理（性能优化）
public interface IDataService
{
    string GetData(string key);
}

public class ExpensiveDataService : IDataService
{
    public string GetData(string key)
    {
        Console.WriteLine($""从数据库获取数据: {key} (耗时操作)"");
        // 模拟耗时操作
        System.Threading.Thread.Sleep(1000);
        return $""数据内容: {key}"";
    }
}

public class CachingProxy : IDataService
{
    private ExpensiveDataService _service;
    private Dictionary<string, string> _cache = new Dictionary<string, string>();
    
    public CachingProxy()
    {
        _service = new ExpensiveDataService();
    }
    
    public string GetData(string key)
    {
        if (_cache.ContainsKey(key))
        {
            Console.WriteLine($""从缓存获取数据: {key}"");
            return _cache[key];
        }
        
        string data = _service.GetData(key);
        _cache[key] = data;
        Console.WriteLine($""数据已缓存: {key}"");
        return data;
    }
    
    public void ClearCache()
    {
        _cache.Clear();
        Console.WriteLine(""缓存已清空"");
    }
}

// 使用示例
IDataService service = new CachingProxy();
string data1 = service.GetData(""user1""); // 从数据库获取
string data2 = service.GetData(""user1""); // 从缓存获取
string data3 = service.GetData(""user2""); // 从数据库获取"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Image Proxy (Lazy Loading)
public interface IImage
{
    void Display();
}

public class RealImage : IImage
{
    private string _fileName;
    
    public RealImage(string fileName)
    {
        _fileName = fileName;
        LoadFromDisk();
    }
    
    private void LoadFromDisk()
    {
        Console.WriteLine($""Loading image from disk: {_fileName}"");
    }
    
    public void Display()
    {
        Console.WriteLine($""Displaying image: {_fileName}"");
    }
}

public class ProxyImage : IImage
{
    private RealImage? _realImage;
    private string _fileName;
    
    public ProxyImage(string fileName)
    {
        _fileName = fileName;
    }
    
    public void Display()
    {
        if (_realImage == null)
        {
            _realImage = new RealImage(_fileName);
        }
        _realImage.Display();
    }
}

// Usage
IImage image = new ProxyImage(""photo.jpg"");
image.Display();",
                    @"// Example 2: Access Control Proxy (Permission Validation)
public interface ISensitiveData
{
    void Access();
}

public class SensitiveData : ISensitiveData
{
    public void Access()
    {
        Console.WriteLine(""Accessing sensitive data..."");
    }
}

public class AccessControlProxy : ISensitiveData
{
    private SensitiveData? _sensitiveData;
    private string _userRole;
    
    public AccessControlProxy(string userRole)
    {
        _userRole = userRole;
    }
    
    public void Access()
    {
        if (_userRole == ""Admin"")
        {
            if (_sensitiveData == null)
            {
                _sensitiveData = new SensitiveData();
            }
            _sensitiveData.Access();
        }
        else
        {
            Console.WriteLine(""Access denied"");
        }
    }
}

// Usage
ISensitiveData data = new AccessControlProxy(""Admin"");
data.Access();",
                    @"// Example 3: Caching Proxy (Performance Optimization)
public interface IDataService
{
    string GetData(string key);
}

public class ExpensiveDataService : IDataService
{
    public string GetData(string key)
    {
        Console.WriteLine($""Fetching data from database: {key}"");
        return $""Data: {key}"";
    }
}

public class CachingProxy : IDataService
{
    private ExpensiveDataService _service;
    private Dictionary<string, string> _cache = new Dictionary<string, string>();
    
    public CachingProxy()
    {
        _service = new ExpensiveDataService();
    }
    
    public string GetData(string key)
    {
        if (_cache.ContainsKey(key))
        {
            Console.WriteLine($""Getting from cache: {key}"");
            return _cache[key];
        }
        
        string data = _service.GetData(key);
        _cache[key] = data;
        return data;
    }
}

// Usage
IDataService service = new CachingProxy();
service.GetData(""user1"");
service.GetData(""user1""); // From cache"
                }
            };
        }

        private DesignPattern CreateChainOfResponsibilityPattern()
        {
            return new DesignPattern
            {
                Id = "chain", Name = "责任链模式", NameEn = "Chain of Responsibility Pattern", Category = PatternCategory.Behavioral,
                Description = "责任链模式使多个对象都有机会处理请求，将这些对象连成一条链传递请求。",
                DescriptionEn = "The Chain of Responsibility pattern gives multiple objects a chance to handle a request, chaining them to pass requests along.",
                Function = "1. 解耦请求发送者和接收者\n2. 动态组织处理链\n3. 灵活分配责任",
                FunctionEn = "1. Decouple request sender and receiver\n2. Dynamically organize processing chain\n3. Flexibly assign responsibilities",
                LifeExample = "就像公司的审批流程。请假申请依次传递给主管、经理、总经理，每个都有机会处理。",
                LifeExampleEn = "Like company approval process. Leave request passes to supervisor, manager, GM, each has chance to handle.",
                Examples = new List<string>
                {
                    @"// 示例1: 审批流程责任链（请假审批）
public abstract class Approver
{
    protected Approver? _nextApprover;
    protected string _name;
    
    public Approver(string name)
    {
        _name = name;
    }
    
    public void SetNext(Approver approver)
    {
        _nextApprover = approver;
    }
    
    public abstract void ProcessRequest(LeaveRequest request);
}

public class LeaveRequest
{
    public string EmployeeName { get; set; } = string.Empty;
    public int Days { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class Supervisor : Approver
{
    public Supervisor(string name) : base(name) { }
    
    public override void ProcessRequest(LeaveRequest request)
    {
        if (request.Days <= 3)
        {
            Console.WriteLine($""主管 {_name} 批准了 {request.EmployeeName} 的 {request.Days} 天请假申请"");
        }
        else if (_nextApprover != null)
        {
            Console.WriteLine($""主管 {_name} 无法批准，转交给上级"");
            _nextApprover.ProcessRequest(request);
        }
    }
}

public class Manager : Approver
{
    public Manager(string name) : base(name) { }
    
    public override void ProcessRequest(LeaveRequest request)
    {
        if (request.Days <= 7)
        {
            Console.WriteLine($""经理 {_name} 批准了 {request.EmployeeName} 的 {request.Days} 天请假申请"");
        }
        else if (_nextApprover != null)
        {
            Console.WriteLine($""经理 {_name} 无法批准，转交给上级"");
            _nextApprover.ProcessRequest(request);
        }
    }
}

public class GeneralManager : Approver
{
    public GeneralManager(string name) : base(name) { }
    
    public override void ProcessRequest(LeaveRequest request)
    {
        if (request.Days <= 15)
        {
            Console.WriteLine($""总经理 {_name} 批准了 {request.EmployeeName} 的 {request.Days} 天请假申请"");
        }
        else
        {
            Console.WriteLine($""总经理 {_name} 拒绝了 {request.EmployeeName} 的 {request.Days} 天请假申请（超过15天）"");
        }
    }
}

// 使用示例
var supervisor = new Supervisor(""张主管"");
var manager = new Manager(""李经理"");
var gm = new GeneralManager(""王总经理"");

supervisor.SetNext(manager);
manager.SetNext(gm);

var request1 = new LeaveRequest { EmployeeName = ""张三"", Days = 2, Reason = ""事假"" };
supervisor.ProcessRequest(request1);

var request2 = new LeaveRequest { EmployeeName = ""李四"", Days = 5, Reason = ""病假"" };
supervisor.ProcessRequest(request2);

var request3 = new LeaveRequest { EmployeeName = ""王五"", Days = 10, Reason = ""年假"" };
supervisor.ProcessRequest(request3);",
                    @"// 示例2: 日志处理责任链（不同级别的日志）
public abstract class Logger
{
    protected LogLevel _level;
    protected Logger? _nextLogger;
    
    public Logger(LogLevel level)
    {
        _level = level;
    }
    
    public void SetNext(Logger logger)
    {
        _nextLogger = logger;
    }
    
    public void Log(LogLevel level, string message)
    {
        if (_level <= level)
        {
            WriteMessage(message);
        }
        
        if (_nextLogger != null)
        {
            _nextLogger.Log(level, message);
        }
    }
    
    protected abstract void WriteMessage(string message);
}

public enum LogLevel
{
    Debug = 0,
    Info = 1,
    Warning = 2,
    Error = 3
}

public class ConsoleLogger : Logger
{
    public ConsoleLogger(LogLevel level) : base(level) { }
    
    protected override void WriteMessage(string message)
    {
        Console.WriteLine($""[控制台] {_level}: {message}"");
    }
}

public class FileLogger : Logger
{
    public FileLogger(LogLevel level) : base(level) { }
    
    protected override void WriteMessage(string message)
    {
        Console.WriteLine($""[文件] {_level}: {message} (写入日志文件)"");
    }
}

public class EmailLogger : Logger
{
    public EmailLogger(LogLevel level) : base(level) { }
    
    protected override void WriteMessage(string message)
    {
        Console.WriteLine($""[邮件] {_level}: {message} (发送邮件通知)"");
    }
}

// 使用示例
var consoleLogger = new ConsoleLogger(LogLevel.Debug);
var fileLogger = new FileLogger(LogLevel.Info);
var emailLogger = new EmailLogger(LogLevel.Error);

consoleLogger.SetNext(fileLogger);
fileLogger.SetNext(emailLogger);

consoleLogger.Log(LogLevel.Debug, ""调试信息"");
consoleLogger.Log(LogLevel.Info, ""一般信息"");
consoleLogger.Log(LogLevel.Warning, ""警告信息"");
consoleLogger.Log(LogLevel.Error, ""错误信息"");",
                    @"// 示例3: 请求处理责任链（Web请求过滤器）
public abstract class RequestHandler
{
    protected RequestHandler? _nextHandler;
    
    public void SetNext(RequestHandler handler)
    {
        _nextHandler = handler;
    }
    
    public abstract void Handle(HttpRequest request);
}

public class HttpRequest
{
    public string Method { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
    public bool IsAuthenticated { get; set; }
}

public class AuthenticationHandler : RequestHandler
{
    public override void Handle(HttpRequest request)
    {
        if (request.Headers.ContainsKey(""Authorization""))
        {
            request.IsAuthenticated = true;
            Console.WriteLine(""身份验证通过"");
        }
        else
        {
            Console.WriteLine(""身份验证失败，请求被拒绝"");
            return;
        }
        
        if (_nextHandler != null)
        {
            _nextHandler.Handle(request);
        }
    }
}

public class AuthorizationHandler : RequestHandler
{
    public override void Handle(HttpRequest request)
    {
        if (!request.IsAuthenticated)
        {
            Console.WriteLine(""未认证，跳过授权检查"");
            return;
        }
        
        if (request.Path.StartsWith(""admin""))
        {
            if (request.Headers.ContainsKey(""AdminRole""))
            {
                Console.WriteLine(""授权检查通过"");
            }
            else
            {
                Console.WriteLine(""授权失败，无管理员权限"");
                return;
            }
        }
        else
        {
            Console.WriteLine(""授权检查通过（普通用户）"");
        }
        
        if (_nextHandler != null)
        {
            _nextHandler.Handle(request);
        }
    }
}

public class LoggingHandler : RequestHandler
{
    public override void Handle(HttpRequest request)
    {
        Console.WriteLine($""记录请求: {request.Method} {request.Path}"");
        
        if (_nextHandler != null)
        {
            _nextHandler.Handle(request);
        }
    }
}

// 使用示例
var authHandler = new AuthenticationHandler();
var authzHandler = new AuthorizationHandler();
var loggingHandler = new LoggingHandler();

authHandler.SetNext(authzHandler);
authzHandler.SetNext(loggingHandler);

var request = new HttpRequest
{
    Method = ""GET"",
    Path = ""admin/users"",
    Headers = new Dictionary<string, string> { { ""Authorization"", ""Bearer token"" }, { ""AdminRole"", ""true"" } }
};

authHandler.Handle(request);"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Approval Chain (Leave Request)
public abstract class Approver
{
    protected Approver? _nextApprover;
    protected string _name;
    
    public Approver(string name)
    {
        _name = name;
    }
    
    public void SetNext(Approver approver)
    {
        _nextApprover = approver;
    }
    
    public abstract void ProcessRequest(LeaveRequest request);
}

public class LeaveRequest
{
    public string EmployeeName { get; set; } = string.Empty;
    public int Days { get; set; }
}

public class Supervisor : Approver
{
    public Supervisor(string name) : base(name) { }
    
    public override void ProcessRequest(LeaveRequest request)
    {
        if (request.Days <= 3)
        {
            Console.WriteLine($""Supervisor {_name} approved {request.EmployeeName}'s {request.Days} days leave"");
        }
        else if (_nextApprover != null)
        {
            _nextApprover.ProcessRequest(request);
        }
    }
}

public class Manager : Approver
{
    public Manager(string name) : base(name) { }
    
    public override void ProcessRequest(LeaveRequest request)
    {
        if (request.Days <= 7)
        {
            Console.WriteLine($""Manager {_name} approved {request.EmployeeName}'s {request.Days} days leave"");
        }
        else if (_nextApprover != null)
        {
            _nextApprover.ProcessRequest(request);
        }
    }
}

// Usage
var supervisor = new Supervisor(""John"");
var manager = new Manager(""Mary"");
supervisor.SetNext(manager);

var request = new LeaveRequest { EmployeeName = ""Tom"", Days = 5 };
supervisor.ProcessRequest(request);",
                    @"// Example 2: Logger Chain (Different Log Levels)
public abstract class Logger
{
    protected LogLevel _level;
    protected Logger? _nextLogger;
    
    public Logger(LogLevel level)
    {
        _level = level;
    }
    
    public void SetNext(Logger logger)
    {
        _nextLogger = logger;
    }
    
    public void Log(LogLevel level, string message)
    {
        if (_level <= level)
        {
            WriteMessage(message);
        }
        
        if (_nextLogger != null)
        {
            _nextLogger.Log(level, message);
        }
    }
    
    protected abstract void WriteMessage(string message);
}

public enum LogLevel
{
    Debug = 0,
    Info = 1,
    Error = 2
}

public class ConsoleLogger : Logger
{
    public ConsoleLogger(LogLevel level) : base(level) { }
    
    protected override void WriteMessage(string message)
    {
        Console.WriteLine($""Console: {message}"");
    }
}

// Usage
var logger = new ConsoleLogger(LogLevel.Info);
logger.Log(LogLevel.Info, ""Message"");",
                    @"// Example 3: Request Handler Chain (Web Request Filters)
public abstract class RequestHandler
{
    protected RequestHandler? _nextHandler;
    
    public void SetNext(RequestHandler handler)
    {
        _nextHandler = handler;
    }
    
    public abstract void Handle(HttpRequest request);
}

public class HttpRequest
{
    public string Path { get; set; } = string.Empty;
    public bool IsAuthenticated { get; set; }
}

public class AuthenticationHandler : RequestHandler
{
    public override void Handle(HttpRequest request)
    {
        request.IsAuthenticated = true;
        Console.WriteLine(""Authenticated"");
        
        if (_nextHandler != null)
        {
            _nextHandler.Handle(request);
        }
    }
}

// Usage
var handler = new AuthenticationHandler();
var request = new HttpRequest { Path = ""/api"" };
handler.Handle(request);"
                }
            };
        }

        private DesignPattern CreateCommandPattern()
        {
            return new DesignPattern
            {
                Id = "command", Name = "命令模式", NameEn = "Command Pattern", Category = PatternCategory.Behavioral,
                Description = "命令模式将请求封装成对象，从而可以用不同的请求对客户进行参数化。",
                DescriptionEn = "The Command pattern encapsulates a request as an object, letting you parameterize clients with different requests.",
                Function = "1. 封装请求\n2. 支持撤销重做\n3. 记录操作日志",
                FunctionEn = "1. Encapsulate requests\n2. Support undo/redo\n3. Log operations",
                LifeExample = "就像餐厅点餐。订单是命令对象，可以取消、修改，或查看历史。",
                LifeExampleEn = "Like restaurant ordering. Order is command object, can cancel, modify, or view history.",
                Examples = new List<string>
                {
                    @"// 示例1: 文本编辑器命令（撤销/重做）
public interface ICommand
{
    void Execute();
    void Undo();
}

public class TextEditor
{
    private string _text = string.Empty;
    
    public void Insert(string text, int position)
    {
        _text = _text.Insert(position, text);
        Console.WriteLine($""插入文本: {text}, 当前位置: {position}"");
        Console.WriteLine($""当前文本: {_text}"");
    }
    
    public void Delete(int position, int length)
    {
        string deleted = _text.Substring(position, length);
        _text = _text.Remove(position, length);
        Console.WriteLine($""删除文本: {deleted}, 位置: {position}, 长度: {length}"");
        Console.WriteLine($""当前文本: {_text}"");
    }
    
    public string GetText() => _text;
    public void SetText(string text) => _text = text;
}

public class InsertCommand : ICommand
{
    private TextEditor _editor;
    private string _text;
    private int _position;
    
    public InsertCommand(TextEditor editor, string text, int position)
    {
        _editor = editor;
        _text = text;
        _position = position;
    }
    
    public void Execute()
    {
        _editor.Insert(_text, _position);
    }
    
    public void Undo()
    {
        _editor.Delete(_position, _text.Length);
    }
}

public class DeleteCommand : ICommand
{
    private TextEditor _editor;
    private int _position;
    private int _length;
    private string _deletedText = string.Empty;
    
    public DeleteCommand(TextEditor editor, int position, int length)
    {
        _editor = editor;
        _position = position;
        _length = length;
    }
    
    public void Execute()
    {
        _deletedText = _editor.GetText().Substring(_position, _length);
        _editor.Delete(_position, _length);
    }
    
    public void Undo()
    {
        _editor.Insert(_deletedText, _position);
    }
}

public class CommandHistory
{
    private Stack<ICommand> _history = new Stack<ICommand>();
    private Stack<ICommand> _redoStack = new Stack<ICommand>();
    
    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _history.Push(command);
        _redoStack.Clear();
    }
    
    public void Undo()
    {
        if (_history.Count > 0)
        {
            var command = _history.Pop();
            command.Undo();
            _redoStack.Push(command);
        }
    }
    
    public void Redo()
    {
        if (_redoStack.Count > 0)
        {
            var command = _redoStack.Pop();
            command.Execute();
            _history.Push(command);
        }
    }
}

// 使用示例
var editor = new TextEditor();
var history = new CommandHistory();

var insert1 = new InsertCommand(editor, ""Hello "", 0);
history.ExecuteCommand(insert1);

var insert2 = new InsertCommand(editor, ""World"", 6);
history.ExecuteCommand(insert2);

history.Undo();
history.Redo();",
                    @"// 示例2: 智能家居命令（遥控器控制）
public interface IDeviceCommand
{
    void Execute();
    void Undo();
}

public class Light
{
    private bool _isOn = false;
    private int _brightness = 50;
    
    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine(""灯已打开"");
    }
    
    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine(""灯已关闭"");
    }
    
    public void SetBrightness(int level)
    {
        _brightness = Math.Max(0, Math.Min(100, level));
        Console.WriteLine($""亮度设置为: {_brightness}%"");
    }
    
    public bool IsOn => _isOn;
    public int Brightness => _brightness;
}

public class TurnOnLightCommand : IDeviceCommand
{
    private Light _light;
    
    public TurnOnLightCommand(Light light)
    {
        _light = light;
    }
    
    public void Execute()
    {
        _light.TurnOn();
    }
    
    public void Undo()
    {
        _light.TurnOff();
    }
}

public class SetBrightnessCommand : IDeviceCommand
{
    private Light _light;
    private int _newBrightness;
    private int _oldBrightness;
    
    public SetBrightnessCommand(Light light, int brightness)
    {
        _light = light;
        _newBrightness = brightness;
        _oldBrightness = light.Brightness;
    }
    
    public void Execute()
    {
        _light.SetBrightness(_newBrightness);
    }
    
    public void Undo()
    {
        _light.SetBrightness(_oldBrightness);
    }
}

public class RemoteControl
{
    private IDeviceCommand? _lastCommand;
    
    public void PressButton(IDeviceCommand command)
    {
        command.Execute();
        _lastCommand = command;
    }
    
    public void PressUndo()
    {
        if (_lastCommand != null)
        {
            _lastCommand.Undo();
        }
    }
}

// 使用示例
var light = new Light();
var remote = new RemoteControl();

remote.PressButton(new TurnOnLightCommand(light));
remote.PressButton(new SetBrightnessCommand(light, 80));
remote.PressUndo();
remote.PressUndo();",
                    @"// 示例3: 数据库操作命令（事务管理）
public interface IDatabaseCommand
{
    void Execute();
    void Rollback();
    bool CanExecute();
}

public class Database
{
    private Dictionary<string, string> _data = new Dictionary<string, string>();
    
    public void Insert(string key, string value)
    {
        _data[key] = value;
        Console.WriteLine($""插入数据: {key} = {value}"");
    }
    
    public void Update(string key, string value)
    {
        if (_data.ContainsKey(key))
        {
            _data[key] = value;
            Console.WriteLine($""更新数据: {key} = {value}"");
        }
    }
    
    public void Delete(string key)
    {
        if (_data.ContainsKey(key))
        {
            _data.Remove(key);
            Console.WriteLine($""删除数据: {key}"");
        }
    }
    
    public bool ContainsKey(string key) => _data.ContainsKey(key);
    public string GetValue(string key) => _data.ContainsKey(key) ? _data[key] : string.Empty;
}

public class InsertCommand : IDatabaseCommand
{
    private Database _db;
    private string _key;
    private string _value;
    
    public InsertCommand(Database db, string key, string value)
    {
        _db = db;
        _key = key;
        _value = value;
    }
    
    public bool CanExecute() => !_db.ContainsKey(_key);
    
    public void Execute()
    {
        if (CanExecute())
        {
            _db.Insert(_key, _value);
        }
        else
        {
            Console.WriteLine($""插入失败: 键 {_key} 已存在"");
        }
    }
    
    public void Rollback()
    {
        _db.Delete(_key);
        Console.WriteLine($""回滚: 删除 {_key}"");
    }
}

public class Transaction
{
    private List<IDatabaseCommand> _commands = new List<IDatabaseCommand>();
    
    public void AddCommand(IDatabaseCommand command)
    {
        _commands.Add(command);
    }
    
    public void Execute()
    {
        Console.WriteLine(""开始事务"");
        foreach (var command in _commands)
        {
            if (command.CanExecute())
            {
                command.Execute();
            }
            else
            {
                Console.WriteLine(""命令执行失败，回滚事务"");
                Rollback();
                return;
            }
        }
        Console.WriteLine(""事务提交成功"");
    }
    
    public void Rollback()
    {
        Console.WriteLine(""回滚事务"");
        for (int i = _commands.Count - 1; i >= 0; i--)
        {
            _commands[i].Rollback();
        }
    }
}

// 使用示例
var db = new Database();
var transaction = new Transaction();

transaction.AddCommand(new InsertCommand(db, ""user1"", ""张三""));
transaction.AddCommand(new InsertCommand(db, ""user2"", ""李四""));
transaction.Execute();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Text Editor Commands (Undo/Redo)
public interface ICommand
{
    void Execute();
    void Undo();
}

public class TextEditor
{
    private string _text = string.Empty;
    
    public void Insert(string text, int position)
    {
        _text = _text.Insert(position, text);
        Console.WriteLine($""Insert: {text} at {position}"");
    }
    
    public void Delete(int position, int length)
    {
        _text = _text.Remove(position, length);
        Console.WriteLine($""Delete at {position}, length {length}"");
    }
}

public class InsertCommand : ICommand
{
    private TextEditor _editor;
    private string _text;
    private int _position;
    
    public InsertCommand(TextEditor editor, string text, int position)
    {
        _editor = editor;
        _text = text;
        _position = position;
    }
    
    public void Execute()
    {
        _editor.Insert(_text, _position);
    }
    
    public void Undo()
    {
        _editor.Delete(_position, _text.Length);
    }
}

public class CommandHistory
{
    private Stack<ICommand> _history = new Stack<ICommand>();
    
    public void ExecuteCommand(ICommand command)
    {
        command.Execute();
        _history.Push(command);
    }
    
    public void Undo()
    {
        if (_history.Count > 0)
        {
            _history.Pop().Undo();
        }
    }
}

// Usage
var editor = new TextEditor();
var history = new CommandHistory();
var command = new InsertCommand(editor, ""Hello"", 0);
history.ExecuteCommand(command);
history.Undo();",
                    @"// Example 2: Smart Home Commands (Remote Control)
public interface IDeviceCommand
{
    void Execute();
    void Undo();
}

public class Light
{
    private bool _isOn = false;
    
    public void TurnOn()
    {
        _isOn = true;
        Console.WriteLine(""Light on"");
    }
    
    public void TurnOff()
    {
        _isOn = false;
        Console.WriteLine(""Light off"");
    }
}

public class TurnOnLightCommand : IDeviceCommand
{
    private Light _light;
    
    public TurnOnLightCommand(Light light)
    {
        _light = light;
    }
    
    public void Execute()
    {
        _light.TurnOn();
    }
    
    public void Undo()
    {
        _light.TurnOff();
    }
}

// Usage
var light = new Light();
var command = new TurnOnLightCommand(light);
command.Execute();
command.Undo();",
                    @"// Example 3: Database Commands (Transaction Management)
public interface IDatabaseCommand
{
    void Execute();
    void Rollback();
}

public class Database
{
    private Dictionary<string, string> _data = new Dictionary<string, string>();
    
    public void Insert(string key, string value)
    {
        _data[key] = value;
        Console.WriteLine($""Insert: {key} = {value}"");
    }
    
    public void Delete(string key)
    {
        _data.Remove(key);
        Console.WriteLine($""Delete: {key}"");
    }
}

public class InsertCommand : IDatabaseCommand
{
    private Database _db;
    private string _key;
    private string _value;
    
    public InsertCommand(Database db, string key, string value)
    {
        _db = db;
        _key = key;
        _value = value;
    }
    
    public void Execute()
    {
        _db.Insert(_key, _value);
    }
    
    public void Rollback()
    {
        _db.Delete(_key);
    }
}

// Usage
var db = new Database();
var command = new InsertCommand(db, ""key1"", ""value1"");
command.Execute();
command.Rollback();"
                }
            };
        }

        private DesignPattern CreateInterpreterPattern()
        {
            return new DesignPattern
            {
                Id = "interpreter", Name = "解释器模式", NameEn = "Interpreter Pattern", Category = PatternCategory.Behavioral,
                Description = "解释器模式给定一个语言，定义它的文法表示，并定义一个解释器。",
                DescriptionEn = "The Interpreter pattern defines a grammar for a language and provides an interpreter.",
                Function = "1. 定义语言文法\n2. 解释语言句子\n3. 易于扩展语法",
                FunctionEn = "1. Define language grammar\n2. Interpret language sentences\n3. Easy to extend syntax",
                LifeExample = "就像计算器。输入表达式，计算器按照规则解释并计算结果。",
                LifeExampleEn = "Like calculator. Input expression, calculator interprets and calculates according to rules.",
                Examples = new List<string>
                {
                    @"// 示例1: 简单表达式解释器（加减运算）
public interface IExpression
{
    int Interpret();
}

public class NumberExpression : IExpression
{
    private int _value;
    
    public NumberExpression(int value)
    {
        _value = value;
    }
    
    public int Interpret() => _value;
}

public class AddExpression : IExpression
{
    private IExpression _left;
    private IExpression _right;
    
    public AddExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }
    
    public int Interpret()
    {
        return _left.Interpret() + _right.Interpret();
    }
}

public class SubtractExpression : IExpression
{
    private IExpression _left;
    private IExpression _right;
    
    public SubtractExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }
    
    public int Interpret()
    {
        return _left.Interpret() - _right.Interpret();
    }
}

// 使用示例：计算 (10 + 5) - 3
var ten = new NumberExpression(10);
var five = new NumberExpression(5);
var three = new NumberExpression(3);

var add = new AddExpression(ten, five);
var subtract = new SubtractExpression(add, three);

int result = subtract.Interpret();
Console.WriteLine($""(10 + 5) - 3 = {result}"");",
                    @"// 示例2: SQL WHERE条件解释器
public interface ICondition
{
    bool Evaluate(Dictionary<string, object> context);
}

public class EqualsCondition : ICondition
{
    private string _field;
    private object _value;
    
    public EqualsCondition(string field, object value)
    {
        _field = field;
        _value = value;
    }
    
    public bool Evaluate(Dictionary<string, object> context)
    {
        return context.ContainsKey(_field) && context[_field].Equals(_value);
    }
}

public class AndCondition : ICondition
{
    private ICondition _left;
    private ICondition _right;
    
    public AndCondition(ICondition left, ICondition right)
    {
        _left = left;
        _right = right;
    }
    
    public bool Evaluate(Dictionary<string, object> context)
    {
        return _left.Evaluate(context) && _right.Evaluate(context);
    }
}

public class OrCondition : ICondition
{
    private ICondition _left;
    private ICondition _right;
    
    public OrCondition(ICondition left, ICondition right)
    {
        _left = left;
        _right = right;
    }
    
    public bool Evaluate(Dictionary<string, object> context)
    {
        return _left.Evaluate(context) || _right.Evaluate(context);
    }
}

// 使用示例：WHERE age = 25 AND name = 'John'
var ageCondition = new EqualsCondition(""age"", 25);
var nameCondition = new EqualsCondition(""name"", ""John"");
var andCondition = new AndCondition(ageCondition, nameCondition);

var context = new Dictionary<string, object>
{
    { ""age"", 25 },
    { ""name"", ""John"" }
};

bool result = andCondition.Evaluate(context);
Console.WriteLine($""条件评估结果: {result}"");",
                    @"// 示例3: 正则表达式解释器（简化版）
public interface IPattern
{
    bool Match(string input);
}

public class LiteralPattern : IPattern
{
    private string _literal;
    
    public LiteralPattern(string literal)
    {
        _literal = literal;
    }
    
    public bool Match(string input)
    {
        return input.Contains(_literal);
    }
}

public class SequencePattern : IPattern
{
    private IPattern _first;
    private IPattern _second;
    
    public SequencePattern(IPattern first, IPattern second)
    {
        _first = first;
        _second = second;
    }
    
    public bool Match(string input)
    {
        int firstIndex = input.IndexOf(_first.ToString() ?? """");
        if (firstIndex == -1) return false;
        
        string remaining = input.Substring(firstIndex);
        return _second.Match(remaining);
    }
}

public class AlternationPattern : IPattern
{
    private IPattern _left;
    private IPattern _right;
    
    public AlternationPattern(IPattern left, IPattern right)
    {
        _left = left;
        _right = right;
    }
    
    public bool Match(string input)
    {
        return _left.Match(input) || _right.Match(input);
    }
}

// 使用示例：匹配 ""hello"" 或 ""world""
var helloPattern = new LiteralPattern(""hello"");
var worldPattern = new LiteralPattern(""world"");
var altPattern = new AlternationPattern(helloPattern, worldPattern);

Console.WriteLine(altPattern.Match(""hello there""));
Console.WriteLine(altPattern.Match(""world peace""));"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Simple Expression Interpreter (Add/Subtract)
public interface IExpression
{
    int Interpret();
}

public class NumberExpression : IExpression
{
    private int _value;
    
    public NumberExpression(int value)
    {
        _value = value;
    }
    
    public int Interpret() => _value;
}

public class AddExpression : IExpression
{
    private IExpression _left;
    private IExpression _right;
    
    public AddExpression(IExpression left, IExpression right)
    {
        _left = left;
        _right = right;
    }
    
    public int Interpret()
    {
        return _left.Interpret() + _right.Interpret();
    }
}

// Usage: Calculate 10 + 5
var ten = new NumberExpression(10);
var five = new NumberExpression(5);
var add = new AddExpression(ten, five);
int result = add.Interpret();
Console.WriteLine($""10 + 5 = {result}"");",
                    @"// Example 2: SQL WHERE Condition Interpreter
public interface ICondition
{
    bool Evaluate(Dictionary<string, object> context);
}

public class EqualsCondition : ICondition
{
    private string _field;
    private object _value;
    
    public EqualsCondition(string field, object value)
    {
        _field = field;
        _value = value;
    }
    
    public bool Evaluate(Dictionary<string, object> context)
    {
        return context.ContainsKey(_field) && context[_field].Equals(_value);
    }
}

// Usage
var condition = new EqualsCondition(""age"", 25);
var context = new Dictionary<string, object> { { ""age"", 25 } };
bool result = condition.Evaluate(context);",
                    @"// Example 3: Pattern Matching Interpreter
public interface IPattern
{
    bool Match(string input);
}

public class LiteralPattern : IPattern
{
    private string _literal;
    
    public LiteralPattern(string literal)
    {
        _literal = literal;
    }
    
    public bool Match(string input)
    {
        return input.Contains(_literal);
    }
}

// Usage
var pattern = new LiteralPattern(""hello"");
bool result = pattern.Match(""hello world"");"
                }
            };
        }

        private DesignPattern CreateIteratorPattern()
        {
            return new DesignPattern
            {
                Id = "iterator", Name = "迭代器模式", NameEn = "Iterator Pattern", Category = PatternCategory.Behavioral,
                Description = "迭代器模式提供一种方法顺序访问一个聚合对象中各个元素。",
                DescriptionEn = "The Iterator pattern provides a way to access elements of an aggregate object sequentially.",
                Function = "1. 统一遍历接口\n2. 隐藏内部结构\n3. 支持多种遍历方式",
                FunctionEn = "1. Unified traversal interface\n2. Hide internal structure\n3. Support multiple traversal ways",
                LifeExample = "就像电视遥控器。按'下一个频道'，不需要知道频道如何存储。",
                LifeExampleEn = "Like TV remote. Press 'next channel' without knowing how channels are stored.",
                Examples = new List<string>
                {
                    @"// 示例1: 集合迭代器（自定义集合遍历）
public interface IIterator<T>
{
    bool HasNext();
    T Next();
    void Reset();
}

public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
    int Count { get; }
    T this[int index] { get; }
}

public class BookCollection : IAggregate<string>
{
    private List<string> _books = new List<string>();
    
    public void Add(string book)
    {
        _books.Add(book);
    }
    
    public int Count => _books.Count;
    
    public string this[int index] => _books[index];
    
    public IIterator<string> CreateIterator()
    {
        return new BookIterator(this);
    }
}

public class BookIterator : IIterator<string>
{
    private BookCollection _collection;
    private int _currentIndex = 0;
    
    public BookIterator(BookCollection collection)
    {
        _collection = collection;
    }
    
    public bool HasNext()
    {
        return _currentIndex < _collection.Count;
    }
    
    public string Next()
    {
        if (HasNext())
        {
            return _collection[_currentIndex++];
        }
        throw new InvalidOperationException(""没有更多元素"");
    }
    
    public void Reset()
    {
        _currentIndex = 0;
    }
}

// 使用示例
var collection = new BookCollection();
collection.Add(""设计模式"");
collection.Add(""重构"");
collection.Add(""代码整洁之道"");

var iterator = collection.CreateIterator();
while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}",
                    @"// 示例2: 二叉树迭代器（中序遍历）
public class TreeNode
{
    public int Value { get; set; }
    public TreeNode? Left { get; set; }
    public TreeNode? Right { get; set; }
}

public class BinaryTree
{
    public TreeNode? Root { get; set; }
    
    public IIterator<int> CreateInOrderIterator()
    {
        return new InOrderIterator(this);
    }
}

public class InOrderIterator : IIterator<int>
{
    private BinaryTree _tree;
    private Stack<TreeNode> _stack = new Stack<TreeNode>();
    private TreeNode? _current;
    
    public InOrderIterator(BinaryTree tree)
    {
        _tree = tree;
        _current = tree.Root;
    }
    
    public bool HasNext()
    {
        return _current != null || _stack.Count > 0;
    }
    
    public int Next()
    {
        while (_current != null)
        {
            _stack.Push(_current);
            _current = _current.Left;
        }
        
        _current = _stack.Pop();
        int value = _current.Value;
        _current = _current.Right;
        
        return value;
    }
    
    public void Reset()
    {
        _stack.Clear();
        _current = _tree.Root;
    }
}

// 使用示例
var tree = new BinaryTree
{
    Root = new TreeNode
    {
        Value = 4,
        Left = new TreeNode { Value = 2 },
        Right = new TreeNode { Value = 6 }
    }
};

var iterator = tree.CreateInOrderIterator();
while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}",
                    @"// 示例3: 过滤迭代器（条件过滤）
public class FilterIterator<T> : IIterator<T>
{
    private IIterator<T> _iterator;
    private Func<T, bool> _predicate;
    private T? _next;
    
    public FilterIterator(IIterator<T> iterator, Func<T, bool> predicate)
    {
        _iterator = iterator;
        _predicate = predicate;
        FindNext();
    }
    
    private void FindNext()
    {
        _next = default(T);
        while (_iterator.HasNext())
        {
            var item = _iterator.Next();
            if (_predicate(item))
            {
                _next = item;
                return;
            }
        }
    }
    
    public bool HasNext()
    {
        return _next != null && !_next.Equals(default(T));
    }
    
    public T Next()
    {
        if (!HasNext())
            throw new InvalidOperationException();
        
        var result = _next;
        FindNext();
        return result;
    }
    
    public void Reset()
    {
        _iterator.Reset();
        FindNext();
    }
}

// 使用示例
var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
var bookCollection = new BookCollection();
foreach (var num in numbers)
{
    bookCollection.Add(num.ToString());
}
var iterator = bookCollection.CreateIterator();
var evenIterator = new FilterIterator<string>(iterator, x => int.Parse(x) % 2 == 0);

while (evenIterator.HasNext())
{
    Console.WriteLine(evenIterator.Next());
}"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Collection Iterator (Custom Collection Traversal)
public interface IIterator<T>
{
    bool HasNext();
    T Next();
}

public interface IAggregate<T>
{
    IIterator<T> CreateIterator();
}

public class BookCollection : IAggregate<string>
{
    private List<string> _books = new List<string>();
    
    public void Add(string book)
    {
        _books.Add(book);
    }
    
    public IIterator<string> CreateIterator()
    {
        return new BookIterator(_books);
    }
}

public class BookIterator : IIterator<string>
{
    private List<string> _books;
    private int _index = 0;
    
    public BookIterator(List<string> books)
    {
        _books = books;
    }
    
    public bool HasNext()
    {
        return _index < _books.Count;
    }
    
    public string Next()
    {
        return _books[_index++];
    }
}

// Usage
var collection = new BookCollection();
collection.Add(""Design Patterns"");
var iterator = collection.CreateIterator();
while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}",
                    @"// Example 2: Binary Tree Iterator (In-Order Traversal)
public class TreeNode
{
    public int Value { get; set; }
    public TreeNode? Left { get; set; }
    public TreeNode? Right { get; set; }
}

public class BinaryTree
{
    public TreeNode? Root { get; set; }
    
    public IIterator<int> CreateIterator()
    {
        return new InOrderIterator(this);
    }
}

// Usage
var tree = new BinaryTree { Root = new TreeNode { Value = 1 } };
var iterator = tree.CreateIterator();
while (iterator.HasNext())
{
    Console.WriteLine(iterator.Next());
}",
                    @"// Example 3: Filter Iterator (Conditional Filtering)
public class FilterIterator<T> : IIterator<T>
{
    private IIterator<T> _iterator;
    private Func<T, bool> _predicate;
    
    public FilterIterator(IIterator<T> iterator, Func<T, bool> predicate)
    {
        _iterator = iterator;
        _predicate = predicate;
    }
    
    public bool HasNext()
    {
        while (_iterator.HasNext())
        {
            var item = _iterator.Next();
            if (_predicate(item))
                return true;
        }
        return false;
    }
    
    public T Next()
    {
        return _iterator.Next();
    }
}

// Usage
var collection = new BookCollection();
collection.Add(""1"");
collection.Add(""2"");
var baseIterator = collection.CreateIterator();
var iterator = new FilterIterator<string>(baseIterator, x => int.Parse(x) % 2 == 0);"
                }
            };
        }

        private DesignPattern CreateMediatorPattern()
        {
            return new DesignPattern
            {
                Id = "mediator", Name = "中介者模式", NameEn = "Mediator Pattern", Category = PatternCategory.Behavioral,
                Description = "中介者模式用一个中介对象来封装一系列的对象交互。",
                DescriptionEn = "The Mediator pattern defines an object that encapsulates how a set of objects interact.",
                Function = "1. 降低对象间耦合\n2. 集中控制交互\n3. 易于维护",
                FunctionEn = "1. Reduce coupling between objects\n2. Centralize interaction control\n3. Easy to maintain",
                LifeExample = "就像机场管制塔。飞机通过管制塔协调，不直接相互通信。",
                LifeExampleEn = "Like airport control tower. Planes coordinate through tower, don't communicate directly.",
                Examples = new List<string>
                {
                    @"// 示例1: 聊天室中介者（用户通信）
public abstract class User
{
    protected IChatMediator _mediator;
    protected string _name;
    
    public User(IChatMediator mediator, string name)
    {
        _mediator = mediator;
        _name = name;
    }
    
    public abstract void Send(string message);
    public abstract void Receive(string message, string from);
}

public interface IChatMediator
{
    void SendMessage(string message, User user);
    void AddUser(User user);
}

public class ChatMediator : IChatMediator
{
    private List<User> _users = new List<User>();
    
    public void AddUser(User user)
    {
        _users.Add(user);
    }
    
    public void SendMessage(string message, User sender)
    {
        foreach (var user in _users)
        {
            if (user != sender)
            {
                user.Receive(message, sender._name);
            }
        }
    }
}

public class ChatUser : User
{
    public ChatUser(IChatMediator mediator, string name) : base(mediator, name) { }
    
    public override void Send(string message)
    {
        Console.WriteLine($""{_name} 发送: {message}"");
        _mediator.SendMessage(message, this);
    }
    
    public override void Receive(string message, string from)
    {
        Console.WriteLine($""{_name} 收到来自 {from} 的消息: {message}"");
    }
}

// 使用示例
var mediator = new ChatMediator();
var user1 = new ChatUser(mediator, ""张三"");
var user2 = new ChatUser(mediator, ""李四"");
var user3 = new ChatUser(mediator, ""王五"");

mediator.AddUser(user1);
mediator.AddUser(user2);
mediator.AddUser(user3);

user1.Send(""大家好！"");",
                    @"// 示例2: 飞机调度中介者（机场控制塔）
public abstract class Aircraft
{
    protected IAirTrafficControl _atc;
    protected string _callSign;
    
    public Aircraft(IAirTrafficControl atc, string callSign)
    {
        _atc = atc;
        _callSign = callSign;
    }
    
    public abstract void RequestLanding();
    public abstract void Notify(string message);
}

public interface IAirTrafficControl
{
    void RequestLanding(Aircraft aircraft);
    void RegisterAircraft(Aircraft aircraft);
}

public class AirTrafficControl : IAirTrafficControl
{
    private List<Aircraft> _aircrafts = new List<Aircraft>();
    private Aircraft? _landingAircraft;
    
    public void RegisterAircraft(Aircraft aircraft)
    {
        _aircrafts.Add(aircraft);
    }
    
    public void RequestLanding(Aircraft aircraft)
    {
        if (_landingAircraft == null)
        {
            _landingAircraft = aircraft;
            aircraft.Notify(""允许降落"");
        }
        else
        {
            aircraft.Notify(""跑道被占用，请等待"");
        }
    }
}

public class CommercialAircraft : Aircraft
{
    public CommercialAircraft(IAirTrafficControl atc, string callSign) : base(atc, callSign) { }
    
    public override void RequestLanding()
    {
        Console.WriteLine($""{_callSign} 请求降落"");
        _atc.RequestLanding(this);
    }
    
    public override void Notify(string message)
    {
        Console.WriteLine($""{_callSign} 收到通知: {message}"");
    }
}

// 使用示例
var atc = new AirTrafficControl();
var flight1 = new CommercialAircraft(atc, ""CA123"");
var flight2 = new CommercialAircraft(atc, ""UA456"");

atc.RegisterAircraft(flight1);
atc.RegisterAircraft(flight2);

flight1.RequestLanding();
flight2.RequestLanding();",
                    @"// 示例3: 组件通信中介者（UI组件协调）
public abstract class Component
{
    protected IMediator _mediator;
    
    public Component(IMediator mediator)
    {
        _mediator = mediator;
    }
}

public interface IMediator
{
    void Notify(Component sender, string eventName);
}

public class DialogMediator : IMediator
{
    private Button? _button;
    private TextBox? _textBox;
    private Label? _label;
    
    public void SetButton(Button button) => _button = button;
    public void SetTextBox(TextBox textBox) => _textBox = textBox;
    public void SetLabel(Label label) => _label = label;
    
    public void Notify(Component sender, string eventName)
    {
        if (sender == _button && eventName == ""Click"")
        {
            _label?.SetText(_textBox?.GetText() ?? """");
        }
        else if (sender == _textBox && eventName == ""TextChanged"")
        {
            _button?.SetEnabled(!string.IsNullOrEmpty(_textBox.GetText()));
        }
    }
}

public class Button : Component
{
    private bool _enabled = true;
    
    public Button(IMediator mediator) : base(mediator) { }
    
    public void Click()
    {
        if (_enabled)
        {
            Console.WriteLine(""按钮被点击"");
            _mediator.Notify(this, ""Click"");
        }
    }
    
    public void SetEnabled(bool enabled)
    {
        _enabled = enabled;
        Console.WriteLine($""按钮状态: {(_enabled ? ""启用"" : ""禁用"")}"");
    }
}

public class TextBox : Component
{
    private string _text = string.Empty;
    
    public TextBox(IMediator mediator) : base(mediator) { }
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""文本框内容: {_text}"");
        _mediator.Notify(this, ""TextChanged"");
    }
    
    public string GetText() => _text;
}

public class Label : Component
{
    private string _text = string.Empty;
    
    public Label(IMediator mediator) : base(mediator) { }
    
    public void SetText(string text)
    {
        _text = text;
        Console.WriteLine($""标签显示: {_text}"");
    }
}

// 使用示例
var mediator = new DialogMediator();
var button = new Button(mediator);
var textBox = new TextBox(mediator);
var label = new Label(mediator);

mediator.SetButton(button);
mediator.SetTextBox(textBox);
mediator.SetLabel(label);

textBox.SetText(""Hello"");
button.Click();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Chat Room Mediator (User Communication)
public abstract class User
{
    protected IChatMediator _mediator;
    protected string _name;
    
    public User(IChatMediator mediator, string name)
    {
        _mediator = mediator;
        _name = name;
    }
    
    public abstract void Send(string message);
}

public interface IChatMediator
{
    void SendMessage(string message, User user);
}

public class ChatMediator : IChatMediator
{
    private List<User> _users = new List<User>();
    
    public void SendMessage(string message, User sender)
    {
        foreach (var user in _users)
        {
            if (user != sender)
            {
                // user.Receive(message);
            }
        }
    }
}

public class ChatUser : User
{
    public ChatUser(IChatMediator mediator, string name) : base(mediator, name) { }
    
    public override void Send(string message)
    {
        Console.WriteLine($""{_name} sends: {message}"");
        _mediator.SendMessage(message, this);
    }
}

// Usage
var mediator = new ChatMediator();
var user = new ChatUser(mediator, ""John"");
user.Send(""Hello"");",
                    @"// Example 2: Aircraft Mediator (Air Traffic Control)
public interface IAirTrafficControl
{
    void RequestLanding(Aircraft aircraft);
}

public class AirTrafficControl : IAirTrafficControl
{
    public void RequestLanding(Aircraft aircraft)
    {
        Console.WriteLine(""Landing approved"");
    }
}

public class Aircraft
{
    private IAirTrafficControl _atc;
    
    public Aircraft(IAirTrafficControl atc)
    {
        _atc = atc;
    }
    
    public void RequestLanding()
    {
        _atc.RequestLanding(this);
    }
}

// Usage
var atc = new AirTrafficControl();
var aircraft = new Aircraft(atc);
aircraft.RequestLanding();",
                    @"// Example 3: UI Component Mediator
public interface IMediator
{
    void Notify(Component sender, string eventName);
}

public class DialogMediator : IMediator
{
    public void Notify(Component sender, string eventName)
    {
        Console.WriteLine($""Event: {eventName}"");
    }
}

public class Button : Component
{
    public Button(IMediator mediator) : base(mediator) { }
    
    public void Click()
    {
        _mediator.Notify(this, ""Click"");
    }
}

public class Component
{
    protected IMediator _mediator;
    
    public Component(IMediator mediator)
    {
        _mediator = mediator;
    }
}

// Usage
var mediator = new DialogMediator();
var button = new Button(mediator);
button.Click();"
                }
            };
        }

        private DesignPattern CreateMementoPattern()
        {
            return new DesignPattern
            {
                Id = "memento", Name = "备忘录模式", NameEn = "Memento Pattern", Category = PatternCategory.Behavioral,
                Description = "备忘录模式捕获一个对象的内部状态，并在该对象之外保存这个状态。",
                DescriptionEn = "The Memento pattern captures and externalizes an object's internal state without violating encapsulation.",
                Function = "1. 保存对象状态\n2. 支持状态恢复\n3. 不破坏封装性",
                FunctionEn = "1. Save object state\n2. Support state restoration\n3. Don't violate encapsulation",
                LifeExample = "就像游戏存档。可以保存进度，失败后读取存档恢复状态。",
                LifeExampleEn = "Like game saving. Can save progress, load save to restore state after failure.",
                Examples = new List<string>
                {
                    @"// 示例1: 文本编辑器备忘录（撤销功能）
public class TextEditorMemento
{
    public string Content { get; private set; }
    public int CursorPosition { get; private set; }
    
    public TextEditorMemento(string content, int cursorPosition)
    {
        Content = content;
        CursorPosition = cursorPosition;
    }
}

public class TextEditor
{
    private string _content = string.Empty;
    private int _cursorPosition = 0;
    
    public void Type(string text)
    {
        _content += text;
        _cursorPosition = _content.Length;
        Console.WriteLine($""输入文本: {text}, 当前内容: {_content}"");
    }
    
    public void Delete(int length)
    {
        if (length <= _content.Length)
        {
            _content = _content.Substring(0, _content.Length - length);
            _cursorPosition = _content.Length;
            Console.WriteLine($""删除 {length} 个字符, 当前内容: {_content}"");
        }
    }
    
    public TextEditorMemento Save()
    {
        Console.WriteLine($""保存状态: {_content}, 光标位置: {_cursorPosition}"");
        return new TextEditorMemento(_content, _cursorPosition);
    }
    
    public void Restore(TextEditorMemento memento)
    {
        _content = memento.Content;
        _cursorPosition = memento.CursorPosition;
        Console.WriteLine($""恢复状态: {_content}, 光标位置: {_cursorPosition}"");
    }
    
    public string GetContent() => _content;
}

public class Caretaker
{
    private Stack<TextEditorMemento> _history = new Stack<TextEditorMemento>();
    
    public void Save(TextEditorMemento memento)
    {
        _history.Push(memento);
    }
    
    public TextEditorMemento? Undo()
    {
        if (_history.Count > 0)
        {
            return _history.Pop();
        }
        return null;
    }
}

// 使用示例
var editor = new TextEditor();
var caretaker = new Caretaker();

editor.Type(""Hello"");
caretaker.Save(editor.Save());

editor.Type("" World"");
caretaker.Save(editor.Save());

editor.Delete(6);
var memento = caretaker.Undo();
if (memento != null)
{
    editor.Restore(memento);
}",
                    @"// 示例2: 游戏状态备忘录（存档系统）
public class GameStateMemento
{
    public int Level { get; private set; }
    public int Score { get; private set; }
    public int Health { get; private set; }
    public List<string> Inventory { get; private set; }
    
    public GameStateMemento(int level, int score, int health, List<string> inventory)
    {
        Level = level;
        Score = score;
        Health = health;
        Inventory = new List<string>(inventory);
    }
}

public class Game
{
    private int _level = 1;
    private int _score = 0;
    private int _health = 100;
    private List<string> _inventory = new List<string>();
    
    public void Play()
    {
        _level++;
        _score += 100;
        _health -= 10;
        Console.WriteLine($""游戏进行中 - 等级: {_level}, 分数: {_score}, 生命值: {_health}"");
    }
    
    public void AddItem(string item)
    {
        _inventory.Add(item);
        Console.WriteLine($""获得物品: {item}"");
    }
    
    public GameStateMemento Save()
    {
        Console.WriteLine(""保存游戏状态"");
        return new GameStateMemento(_level, _score, _health, _inventory);
    }
    
    public void Load(GameStateMemento memento)
    {
        _level = memento.Level;
        _score = memento.Score;
        _health = memento.Health;
        _inventory = new List<string>(memento.Inventory);
        Console.WriteLine($""加载游戏状态 - 等级: {_level}, 分数: {_score}, 生命值: {_health}"");
    }
}

// 使用示例
var game = new Game();
game.Play();
game.AddItem(""剑"");

var save = game.Save();
game.Play();
game.Load(save);",
                    @"// 示例3: 配置管理器备忘录（配置回滚）
public class ConfigurationMemento
{
    public Dictionary<string, string> Settings { get; private set; }
    
    public ConfigurationMemento(Dictionary<string, string> settings)
    {
        Settings = new Dictionary<string, string>(settings);
    }
}

public class ConfigurationManager
{
    private Dictionary<string, string> _settings = new Dictionary<string, string>();
    
    public void SetSetting(string key, string value)
    {
        _settings[key] = value;
        Console.WriteLine($""设置配置: {key} = {value}"");
    }
    
    public string GetSetting(string key)
    {
        return _settings.ContainsKey(key) ? _settings[key] : string.Empty;
    }
    
    public ConfigurationMemento CreateMemento()
    {
        Console.WriteLine(""创建配置快照"");
        return new ConfigurationMemento(_settings);
    }
    
    public void RestoreMemento(ConfigurationMemento memento)
    {
        _settings = new Dictionary<string, string>(memento.Settings);
        Console.WriteLine(""恢复配置快照"");
        foreach (var kvp in _settings)
        {
            Console.WriteLine($""  {kvp.Key} = {kvp.Value}"");
        }
    }
}

// 使用示例
var config = new ConfigurationManager();
config.SetSetting(""Theme"", ""Dark"");
config.SetSetting(""Language"", ""Chinese"");

var memento = config.CreateMemento();
config.SetSetting(""Theme"", ""Light"");
config.SetSetting(""FontSize"", ""14"");

config.RestoreMemento(memento);"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Text Editor Memento (Undo Functionality)
public class TextEditorMemento
{
    public string Content { get; private set; }
    
    public TextEditorMemento(string content)
    {
        Content = content;
    }
}

public class TextEditor
{
    private string _content = string.Empty;
    
    public void Type(string text)
    {
        _content += text;
    }
    
    public TextEditorMemento Save()
    {
        return new TextEditorMemento(_content);
    }
    
    public void Restore(TextEditorMemento memento)
    {
        _content = memento.Content;
    }
}

// Usage
var editor = new TextEditor();
editor.Type(""Hello"");
var memento = editor.Save();
editor.Type("" World"");
editor.Restore(memento);",
                    @"// Example 2: Game State Memento (Save System)
public class GameStateMemento
{
    public int Level { get; private set; }
    public int Score { get; private set; }
    
    public GameStateMemento(int level, int score)
    {
        Level = level;
        Score = score;
    }
}

public class Game
{
    private int _level = 1;
    private int _score = 0;
    
    public GameStateMemento Save()
    {
        return new GameStateMemento(_level, _score);
    }
    
    public void Load(GameStateMemento memento)
    {
        _level = memento.Level;
        _score = memento.Score;
    }
}

// Usage
var game = new Game();
var save = game.Save();
game.Load(save);",
                    @"// Example 3: Configuration Memento (Config Rollback)
public class ConfigurationMemento
{
    public Dictionary<string, string> Settings { get; private set; }
    
    public ConfigurationMemento(Dictionary<string, string> settings)
    {
        Settings = new Dictionary<string, string>(settings);
    }
}

public class ConfigurationManager
{
    private Dictionary<string, string> _settings = new Dictionary<string, string>();
    
    public ConfigurationMemento CreateMemento()
    {
        return new ConfigurationMemento(_settings);
    }
    
    public void RestoreMemento(ConfigurationMemento memento)
    {
        _settings = new Dictionary<string, string>(memento.Settings);
    }
}

// Usage
var config = new ConfigurationManager();
var memento = config.CreateMemento();
config.RestoreMemento(memento);"
                }
            };
        }

        private DesignPattern CreateObserverPattern()
        {
            return new DesignPattern
            {
                Id = "observer", Name = "观察者模式", NameEn = "Observer Pattern", Category = PatternCategory.Behavioral,
                Description = "观察者模式定义对象间的一种一对多的依赖关系，当对象状态改变时，所有依赖它的对象都得到通知。",
                DescriptionEn = "The Observer pattern defines a one-to-many dependency between objects so that when one object changes state, all dependents are notified.",
                Function = "1. 定义依赖关系\n2. 自动通知更新\n3. 松耦合设计",
                FunctionEn = "1. Define dependencies\n2. Automatic notification\n3. Loose coupling design",
                LifeExample = "就像新闻订阅。订阅新闻频道，有新新闻时所有订阅者收到通知。",
                LifeExampleEn = "Like news subscription. Subscribe to news channel, all subscribers notified when news published.",
                Examples = new List<string>
                {
                    @"// 示例1: 新闻发布订阅（观察者模式）
public interface IObserver
{
    void Update(string news);
}

public interface ISubject
{
    void Attach(IObserver observer);
    void Detach(IObserver observer);
    void Notify(string news);
}

public class NewsAgency : ISubject
{
    private List<IObserver> _observers = new List<IObserver>();
    private string _latestNews = string.Empty;
    
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
        Console.WriteLine($""订阅者已添加"");
    }
    
    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
        Console.WriteLine($""订阅者已移除"");
    }
    
    public void Notify(string news)
    {
        _latestNews = news;
        Console.WriteLine($""发布新闻: {news}"");
        foreach (var observer in _observers)
        {
            observer.Update(news);
        }
    }
    
    public void PublishNews(string news)
    {
        Notify(news);
    }
}

public class NewsSubscriber : IObserver
{
    private string _name;
    
    public NewsSubscriber(string name)
    {
        _name = name;
    }
    
    public void Update(string news)
    {
        Console.WriteLine($""{_name} 收到新闻: {news}"");
    }
}

// 使用示例
var agency = new NewsAgency();
var subscriber1 = new NewsSubscriber(""张三"");
var subscriber2 = new NewsSubscriber(""李四"");

agency.Attach(subscriber1);
agency.Attach(subscriber2);

agency.PublishNews(""重要新闻：设计模式发布！"");",
                    @"// 示例2: 股票价格观察者（价格变化通知）
public class StockPrice
{
    private decimal _price;
    private List<IObserver> _observers = new List<IObserver>();
    
    public decimal Price
    {
        get => _price;
        set
        {
            if (_price != value)
            {
                _price = value;
                Notify();
            }
        }
    }
    
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }
    
    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }
    
    private void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update($""股票价格变化: {_price}"");
        }
    }
}

public class StockInvestor : IObserver
{
    private string _name;
    private decimal _targetPrice;
    
    public StockInvestor(string name, decimal targetPrice)
    {
        _name = name;
        _targetPrice = targetPrice;
    }
    
    public void Update(string message)
    {
        Console.WriteLine($""{_name} 收到通知: {message}"");
    }
}

// 使用示例
var stock = new StockPrice();
var investor1 = new StockInvestor(""投资者A"", 100m);
var investor2 = new StockInvestor(""投资者B"", 150m);

stock.Attach(investor1);
stock.Attach(investor2);

stock.Price = 95m;
stock.Price = 105m;",
                    @"// 示例3: 事件驱动观察者（C#事件机制）
public class Button
{
    public event EventHandler<string>? Clicked;
    
    public void Click()
    {
        Console.WriteLine(""按钮被点击"");
        Clicked?.Invoke(this, ""按钮点击事件"");
    }
}

public class Label
{
    private string _text = string.Empty;
    
    public void OnButtonClicked(object? sender, string message)
    {
        _text = ""按钮已点击"";
        Console.WriteLine($""标签更新: {_text}"");
    }
}

public class LoggingService
{
    public void OnButtonClicked(object? sender, string message)
    {
        Console.WriteLine($""[日志] {DateTime.Now}: {message}"");
    }
}

// 使用示例
var button = new Button();
var label = new Label();
var logger = new LoggingService();

button.Clicked += label.OnButtonClicked;
button.Clicked += logger.OnButtonClicked;

button.Click();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: News Subscription (Observer Pattern)
public interface IObserver
{
    void Update(string news);
}

public interface ISubject
{
    void Attach(IObserver observer);
    void Notify(string news);
}

public class NewsAgency : ISubject
{
    private List<IObserver> _observers = new List<IObserver>();
    
    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }
    
    public void Notify(string news)
    {
        foreach (var observer in _observers)
        {
            observer.Update(news);
        }
    }
}

public class NewsSubscriber : IObserver
{
    private string _name;
    
    public NewsSubscriber(string name)
    {
        _name = name;
    }
    
    public void Update(string news)
    {
        Console.WriteLine($""{_name} received: {news}"");
    }
}

// Usage
var agency = new NewsAgency();
var subscriber = new NewsSubscriber(""John"");
agency.Attach(subscriber);
agency.Notify(""Breaking news!"");",
                    @"// Example 2: Stock Price Observer (Price Change Notification)
public class StockPrice
{
    private decimal _price;
    private List<IObserver> _observers = new List<IObserver>();
    
    public decimal Price
    {
        get => _price;
        set
        {
            _price = value;
            Notify();
        }
    }
    
    private void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update($""Price changed: {_price}"");
        }
    }
}

// Usage
var stock = new StockPrice();
stock.Price = 100m;",
                    @"// Example 3: Event-Driven Observer (C# Events)
public class Button
{
    public event EventHandler<string>? Clicked;
    
    public void Click()
    {
        Clicked?.Invoke(this, ""Button clicked"");
    }
}

// Usage
var button = new Button();
button.Clicked += (sender, msg) => Console.WriteLine(msg);
button.Click();"
                }
            };
        }

        private DesignPattern CreateStatePattern()
        {
            return new DesignPattern
            {
                Id = "state", Name = "状态模式", NameEn = "State Pattern", Category = PatternCategory.Behavioral,
                Description = "状态模式允许对象在内部状态发生改变时改变它的行为。",
                DescriptionEn = "The State pattern allows an object to alter its behavior when its internal state changes.",
                Function = "1. 封装状态转换\n2. 简化条件判断\n3. 易于添加新状态",
                FunctionEn = "1. Encapsulate state transitions\n2. Simplify conditionals\n3. Easy to add new states",
                LifeExample = "就像自动售货机。不同状态下按同一按钮有不同行为。",
                LifeExampleEn = "Like vending machine. Same button has different behaviors in different states.",
                Examples = new List<string>
                {
                    @"// 示例1: 自动售货机状态（不同状态不同行为）
public interface IVendingMachineState
{
    void InsertCoin();
    void SelectProduct();
    void Dispense();
}

public class VendingMachine
{
    private IVendingMachineState _state;
    
    public VendingMachine()
    {
        _state = new NoCoinState(this);
    }
    
    public void SetState(IVendingMachineState state)
    {
        _state = state;
    }
    
    public void InsertCoin()
    {
        _state.InsertCoin();
    }
    
    public void SelectProduct()
    {
        _state.SelectProduct();
    }
    
    public void Dispense()
    {
        _state.Dispense();
    }
}

public class NoCoinState : IVendingMachineState
{
    private VendingMachine _machine;
    
    public NoCoinState(VendingMachine machine)
    {
        _machine = machine;
    }
    
    public void InsertCoin()
    {
        Console.WriteLine(""硬币已插入"");
        _machine.SetState(new HasCoinState(_machine));
    }
    
    public void SelectProduct()
    {
        Console.WriteLine(""请先插入硬币"");
    }
    
    public void Dispense()
    {
        Console.WriteLine(""请先插入硬币并选择商品"");
    }
}

public class HasCoinState : IVendingMachineState
{
    private VendingMachine _machine;
    
    public HasCoinState(VendingMachine machine)
    {
        _machine = machine;
    }
    
    public void InsertCoin()
    {
        Console.WriteLine(""已插入硬币，请选择商品"");
    }
    
    public void SelectProduct()
    {
        Console.WriteLine(""商品已选择"");
        _machine.SetState(new SoldState(_machine));
    }
    
    public void Dispense()
    {
        Console.WriteLine(""请先选择商品"");
    }
}

public class SoldState : IVendingMachineState
{
    private VendingMachine _machine;
    
    public SoldState(VendingMachine machine)
    {
        _machine = machine;
    }
    
    public void InsertCoin()
    {
        Console.WriteLine(""正在出货，请稍候"");
    }
    
    public void SelectProduct()
    {
        Console.WriteLine(""正在出货，请稍候"");
    }
    
    public void Dispense()
    {
        Console.WriteLine(""商品已出货"");
        _machine.SetState(new NoCoinState(_machine));
    }
}

// 使用示例
var machine = new VendingMachine();
machine.InsertCoin();
machine.SelectProduct();
machine.Dispense();",
                    @"// 示例2: 文档状态（草稿、审核、发布）
public interface IDocumentState
{
    void Edit();
    void Review();
    void Publish();
}

public class Document
{
    private IDocumentState _state;
    private string _content = string.Empty;
    
    public Document()
    {
        _state = new DraftState(this);
    }
    
    public void SetState(IDocumentState state)
    {
        _state = state;
    }
    
    public void Edit()
    {
        _state.Edit();
    }
    
    public void Review()
    {
        _state.Review();
    }
    
    public void Publish()
    {
        _state.Publish();
    }
    
    public void SetContent(string content)
    {
        _content = content;
        Console.WriteLine($""文档内容: {_content}"");
    }
}

public class DraftState : IDocumentState
{
    private Document _document;
    
    public DraftState(Document document)
    {
        _document = document;
    }
    
    public void Edit()
    {
        Console.WriteLine(""编辑草稿"");
        _document.SetContent(""草稿内容"");
    }
    
    public void Review()
    {
        Console.WriteLine(""提交审核"");
        _document.SetState(new ReviewState(_document));
    }
    
    public void Publish()
    {
        Console.WriteLine(""草稿不能直接发布，请先提交审核"");
    }
}

public class ReviewState : IDocumentState
{
    private Document _document;
    
    public ReviewState(Document document)
    {
        _document = document;
    }
    
    public void Edit()
    {
        Console.WriteLine(""审核中，不能编辑"");
    }
    
    public void Review()
    {
        Console.WriteLine(""审核通过"");
        _document.SetState(new PublishedState(_document));
    }
    
    public void Publish()
    {
        Console.WriteLine(""审核中，不能发布"");
    }
}

public class PublishedState : IDocumentState
{
    private Document _document;
    
    public PublishedState(Document document)
    {
        _document = document;
    }
    
    public void Edit()
    {
        Console.WriteLine(""已发布，不能编辑"");
    }
    
    public void Review()
    {
        Console.WriteLine(""已发布，无需审核"");
    }
    
    public void Publish()
    {
        Console.WriteLine(""文档已发布"");
    }
}

// 使用示例
var doc = new Document();
doc.Edit();
doc.Review();
doc.Review();
doc.Publish();",
                    @"// 示例3: 播放器状态（停止、播放、暂停）
public interface IPlayerState
{
    void Play();
    void Pause();
    void Stop();
}

public class MediaPlayer
{
    private IPlayerState _state;
    private string _currentTrack = string.Empty;
    
    public MediaPlayer()
    {
        _state = new StoppedState(this);
    }
    
    public void SetState(IPlayerState state)
    {
        _state = state;
    }
    
    public void Play()
    {
        _state.Play();
    }
    
    public void Pause()
    {
        _state.Pause();
    }
    
    public void Stop()
    {
        _state.Stop();
    }
    
    public void SetTrack(string track)
    {
        _currentTrack = track;
        Console.WriteLine($""当前曲目: {_currentTrack}"");
    }
}

public class StoppedState : IPlayerState
{
    private MediaPlayer _player;
    
    public StoppedState(MediaPlayer player)
    {
        _player = player;
    }
    
    public void Play()
    {
        Console.WriteLine(""开始播放"");
        _player.SetState(new PlayingState(_player));
    }
    
    public void Pause()
    {
        Console.WriteLine(""已停止，不能暂停"");
    }
    
    public void Stop()
    {
        Console.WriteLine(""已经停止"");
    }
}

public class PlayingState : IPlayerState
{
    private MediaPlayer _player;
    
    public PlayingState(MediaPlayer player)
    {
        _player = player;
    }
    
    public void Play()
    {
        Console.WriteLine(""正在播放"");
    }
    
    public void Pause()
    {
        Console.WriteLine(""暂停播放"");
        _player.SetState(new PausedState(_player));
    }
    
    public void Stop()
    {
        Console.WriteLine(""停止播放"");
        _player.SetState(new StoppedState(_player));
    }
}

public class PausedState : IPlayerState
{
    private MediaPlayer _player;
    
    public PausedState(MediaPlayer player)
    {
        _player = player;
    }
    
    public void Play()
    {
        Console.WriteLine(""继续播放"");
        _player.SetState(new PlayingState(_player));
    }
    
    public void Pause()
    {
        Console.WriteLine(""已经暂停"");
    }
    
    public void Stop()
    {
        Console.WriteLine(""停止播放"");
        _player.SetState(new StoppedState(_player));
    }
}

// 使用示例
var player = new MediaPlayer();
player.SetTrack(""歌曲1"");
player.Play();
player.Pause();
player.Play();
player.Stop();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Vending Machine State (Different Behaviors)
public interface IVendingMachineState
{
    void InsertCoin();
    void SelectProduct();
}

public class VendingMachine
{
    private IVendingMachineState _state;
    
    public VendingMachine()
    {
        _state = new NoCoinState(this);
    }
    
    public void SetState(IVendingMachineState state)
    {
        _state = state;
    }
    
    public void InsertCoin()
    {
        _state.InsertCoin();
    }
}

public class NoCoinState : IVendingMachineState
{
    private VendingMachine _machine;
    
    public NoCoinState(VendingMachine machine)
    {
        _machine = machine;
    }
    
    public void InsertCoin()
    {
        Console.WriteLine(""Coin inserted"");
        _machine.SetState(new HasCoinState(_machine));
    }
    
    public void SelectProduct()
    {
        Console.WriteLine(""Please insert coin first"");
    }
}

public class HasCoinState : IVendingMachineState
{
    private VendingMachine _machine;
    
    public HasCoinState(VendingMachine machine)
    {
        _machine = machine;
    }
    
    public void InsertCoin()
    {
        Console.WriteLine(""Coin already inserted"");
    }
    
    public void SelectProduct()
    {
        Console.WriteLine(""Product selected"");
    }
}

// Usage
var machine = new VendingMachine();
machine.InsertCoin();",
                    @"// Example 2: Document State (Draft, Review, Published)
public interface IDocumentState
{
    void Edit();
    void Publish();
}

public class Document
{
    private IDocumentState _state;
    
    public Document()
    {
        _state = new DraftState(this);
    }
    
    public void SetState(IDocumentState state)
    {
        _state = state;
    }
    
    public void Edit()
    {
        _state.Edit();
    }
}

public class DraftState : IDocumentState
{
    private Document _document;
    
    public DraftState(Document document)
    {
        _document = document;
    }
    
    public void Edit()
    {
        Console.WriteLine(""Editing draft"");
    }
    
    public void Publish()
    {
        Console.WriteLine(""Cannot publish draft"");
    }
}

// Usage
var doc = new Document();
doc.Edit();",
                    @"// Example 3: Media Player State (Stop, Play, Pause)
public interface IPlayerState
{
    void Play();
    void Pause();
}

public class MediaPlayer
{
    private IPlayerState _state;
    
    public MediaPlayer()
    {
        _state = new StoppedState(this);
    }
    
    public void Play()
    {
        _state.Play();
    }
}

public class StoppedState : IPlayerState
{
    private MediaPlayer _player;
    
    public StoppedState(MediaPlayer player)
    {
        _player = player;
    }
    
    public void Play()
    {
        Console.WriteLine(""Start playing"");
        _player.SetState(new PlayingState(_player));
    }
    
    public void Pause()
    {
        Console.WriteLine(""Cannot pause when stopped"");
    }
}

public class PlayingState : IPlayerState
{
    private MediaPlayer _player;
    
    public PlayingState(MediaPlayer player)
    {
        _player = player;
    }
    
    public void Play()
    {
        Console.WriteLine(""Already playing"");
    }
    
    public void Pause()
    {
        Console.WriteLine(""Paused"");
    }
}

// Usage
var player = new MediaPlayer();
player.Play();"
                }
            };
        }

        private DesignPattern CreateStrategyPattern()
        {
            return new DesignPattern
            {
                Id = "strategy", Name = "策略模式", NameEn = "Strategy Pattern", Category = PatternCategory.Behavioral,
                Description = "策略模式定义了一系列算法，把它们封装起来，并且使它们可相互替换。",
                DescriptionEn = "The Strategy pattern defines a family of algorithms, encapsulates each one, and makes them interchangeable.",
                Function = "1. 封装算法\n2. 算法可替换\n3. 消除条件语句",
                FunctionEn = "1. Encapsulate algorithms\n2. Algorithms interchangeable\n3. Eliminate conditionals",
                LifeExample = "就像出行方式。可以选择步行、骑车、开车等不同策略。",
                LifeExampleEn = "Like travel methods. Can choose different strategies: walk, bike, drive, etc.",
                Examples = new List<string>
                {
                    @"// 示例1: 支付策略（不同支付方式）
public interface IPaymentStrategy
{
    void Pay(decimal amount);
    string GetPaymentMethod();
}

public class CreditCardPayment : IPaymentStrategy
{
    private string _cardNumber;
    
    public CreditCardPayment(string cardNumber)
    {
        _cardNumber = cardNumber;
    }
    
    public void Pay(decimal amount)
    {
        Console.WriteLine($""使用信用卡支付: {amount} 元"");
        Console.WriteLine($""卡号: {_cardNumber}"");
        Console.WriteLine(""支付成功"");
    }
    
    public string GetPaymentMethod() => ""信用卡"";
}

public class AlipayPayment : IPaymentStrategy
{
    private string _account;
    
    public AlipayPayment(string account)
    {
        _account = account;
    }
    
    public void Pay(decimal amount)
    {
        Console.WriteLine($""使用支付宝支付: {amount} 元"");
        Console.WriteLine($""账户: {_account}"");
        Console.WriteLine(""支付成功"");
    }
    
    public string GetPaymentMethod() => ""支付宝"";
}

public class WeChatPayment : IPaymentStrategy
{
    private string _account;
    
    public WeChatPayment(string account)
    {
        _account = account;
    }
    
    public void Pay(decimal amount)
    {
        Console.WriteLine($""使用微信支付: {amount} 元"");
        Console.WriteLine($""账户: {_account}"");
        Console.WriteLine(""支付成功"");
    }
    
    public string GetPaymentMethod() => ""微信支付"";
}

public class PaymentContext
{
    private IPaymentStrategy _strategy;
    
    public PaymentContext(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void ExecutePayment(decimal amount)
    {
        Console.WriteLine($""使用 {_strategy.GetPaymentMethod()} 进行支付"");
        _strategy.Pay(amount);
    }
}

// 使用示例
var context = new PaymentContext(new CreditCardPayment(""1234-5678-9012-3456""));
context.ExecutePayment(100m);

context.SetStrategy(new AlipayPayment(""user@alipay.com""));
context.ExecutePayment(200m);",
                    @"// 示例2: 排序策略（不同排序算法）
public interface ISortStrategy
{
    void Sort(List<int> data);
    string GetAlgorithmName();
}

public class BubbleSortStrategy : ISortStrategy
{
    public void Sort(List<int> data)
    {
        Console.WriteLine(""使用冒泡排序"");
        for (int i = 0; i < data.Count - 1; i++)
        {
            for (int j = 0; j < data.Count - i - 1; j++)
            {
                if (data[j] > data[j + 1])
                {
                    int temp = data[j];
                    data[j] = data[j + 1];
                    data[j + 1] = temp;
                }
            }
        }
        Console.WriteLine($""排序结果: {string.Join("", "", data)}"");
    }
    
    public string GetAlgorithmName() => ""冒泡排序"";
}

public class QuickSortStrategy : ISortStrategy
{
    public void Sort(List<int> data)
    {
        Console.WriteLine(""使用快速排序"");
        QuickSort(data, 0, data.Count - 1);
        Console.WriteLine($""排序结果: {string.Join("", "", data)}"");
    }
    
    private void QuickSort(List<int> data, int low, int high)
    {
        if (low < high)
        {
            int pivot = Partition(data, low, high);
            QuickSort(data, low, pivot - 1);
            QuickSort(data, pivot + 1, high);
        }
    }
    
    private int Partition(List<int> data, int low, int high)
    {
        int pivot = data[high];
        int i = low - 1;
        
        for (int j = low; j < high; j++)
        {
            if (data[j] < pivot)
            {
                i++;
                int temp = data[i];
                data[i] = data[j];
                data[j] = temp;
            }
        }
        
        int temp2 = data[i + 1];
        data[i + 1] = data[high];
        data[high] = temp2;
        
        return i + 1;
    }
    
    public string GetAlgorithmName() => ""快速排序"";
}

public class Sorter
{
    private ISortStrategy _strategy;
    
    public Sorter(ISortStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void SetStrategy(ISortStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void SortData(List<int> data)
    {
        Console.WriteLine($""使用 {_strategy.GetAlgorithmName()}"");
        _strategy.Sort(data);
    }
}

// 使用示例
var data = new List<int> { 64, 34, 25, 12, 22, 11, 90 };
var sorter = new Sorter(new BubbleSortStrategy());
sorter.SortData(new List<int>(data));

sorter.SetStrategy(new QuickSortStrategy());
sorter.SortData(new List<int>(data));",
                    @"// 示例3: 压缩策略（不同压缩算法）
public interface ICompressionStrategy
{
    void Compress(string file);
    void Decompress(string file);
    string GetAlgorithmName();
}

public class ZipCompression : ICompressionStrategy
{
    public void Compress(string file)
    {
        Console.WriteLine($""使用ZIP压缩文件: {file}"");
        Console.WriteLine($""压缩后: {file}.zip"");
    }
    
    public void Decompress(string file)
    {
        Console.WriteLine($""使用ZIP解压文件: {file}.zip"");
        Console.WriteLine($""解压后: {file}"");
    }
    
    public string GetAlgorithmName() => ""ZIP"";
}

public class RarCompression : ICompressionStrategy
{
    public void Compress(string file)
    {
        Console.WriteLine($""使用RAR压缩文件: {file}"");
        Console.WriteLine($""压缩后: {file}.rar"");
    }
    
    public void Decompress(string file)
    {
        Console.WriteLine($""使用RAR解压文件: {file}.rar"");
        Console.WriteLine($""解压后: {file}"");
    }
    
    public string GetAlgorithmName() => ""RAR"";
}

public class CompressionContext
{
    private ICompressionStrategy _strategy;
    
    public CompressionContext(ICompressionStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void SetStrategy(ICompressionStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void CompressFile(string file)
    {
        Console.WriteLine($""使用 {_strategy.GetAlgorithmName()} 压缩"");
        _strategy.Compress(file);
    }
    
    public void DecompressFile(string file)
    {
        Console.WriteLine($""使用 {_strategy.GetAlgorithmName()} 解压"");
        _strategy.Decompress(file);
    }
}

// 使用示例
var context = new CompressionContext(new ZipCompression());
context.CompressFile(""document.txt"");

context.SetStrategy(new RarCompression());
context.CompressFile(""image.jpg"");"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Payment Strategy (Different Payment Methods)
public interface IPaymentStrategy
{
    void Pay(decimal amount);
}

public class CreditCardPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($""Pay ${amount} with Credit Card"");
    }
}

public class PayPalPayment : IPaymentStrategy
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($""Pay ${amount} with PayPal"");
    }
}

public class PaymentContext
{
    private IPaymentStrategy _strategy;
    
    public PaymentContext(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void ExecutePayment(decimal amount)
    {
        _strategy.Pay(amount);
    }
}

// Usage
var context = new PaymentContext(new CreditCardPayment());
context.ExecutePayment(100m);",
                    @"// Example 2: Sort Strategy (Different Sort Algorithms)
public interface ISortStrategy
{
    void Sort(List<int> data);
}

public class BubbleSortStrategy : ISortStrategy
{
    public void Sort(List<int> data)
    {
        Console.WriteLine(""Bubble Sort"");
        // Sort implementation
    }
}

public class QuickSortStrategy : ISortStrategy
{
    public void Sort(List<int> data)
    {
        Console.WriteLine(""Quick Sort"");
        // Sort implementation
    }
}

public class Sorter
{
    private ISortStrategy _strategy;
    
    public Sorter(ISortStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void SortData(List<int> data)
    {
        _strategy.Sort(data);
    }
}

// Usage
var sorter = new Sorter(new BubbleSortStrategy());
sorter.SortData(new List<int> { 3, 1, 4, 1, 5 });",
                    @"// Example 3: Compression Strategy (Different Compression Algorithms)
public interface ICompressionStrategy
{
    void Compress(string file);
}

public class ZipCompression : ICompressionStrategy
{
    public void Compress(string file)
    {
        Console.WriteLine($""Compress {file} with ZIP"");
    }
}

public class CompressionContext
{
    private ICompressionStrategy _strategy;
    
    public CompressionContext(ICompressionStrategy strategy)
    {
        _strategy = strategy;
    }
    
    public void CompressFile(string file)
    {
        _strategy.Compress(file);
    }
}

// Usage
var context = new CompressionContext(new ZipCompression());
context.CompressFile(""file.txt"");"
                }
            };
        }

        private DesignPattern CreateTemplateMethodPattern()
        {
            return new DesignPattern
            {
                Id = "template", Name = "模板方法模式", NameEn = "Template Method Pattern", Category = PatternCategory.Behavioral,
                Description = "模板方法模式定义一个操作中算法的骨架，而将一些步骤延迟到子类中。",
                DescriptionEn = "The Template Method pattern defines the skeleton of an algorithm, deferring some steps to subclasses.",
                Function = "1. 定义算法骨架\n2. 子类实现具体步骤\n3. 代码复用",
                FunctionEn = "1. Define algorithm skeleton\n2. Subclasses implement specific steps\n3. Code reuse",
                LifeExample = "就像做菜流程。步骤固定，但每个菜的具体做法不同。",
                LifeExampleEn = "Like cooking process. Steps fixed, but each dish has different specifics.",
                Examples = new List<string>
                {
                    @"// 示例1: 数据处理的模板方法（ETL流程）
public abstract class DataProcessor
{
    // 模板方法：定义算法骨架
    public void Process()
    {
        Console.WriteLine(""=== 开始数据处理 === "");
        Extract();
        Transform();
        Load();
        Console.WriteLine(""=== 数据处理完成 === "");
    }
    
    // 抽象方法：子类必须实现
    protected abstract void Extract();
    protected abstract void Transform();
    protected abstract void Load();
    
    // 钩子方法：可选重写
    protected virtual void Validate()
    {
        Console.WriteLine(""验证数据..."");
    }
}

public class DatabaseProcessor : DataProcessor
{
    protected override void Extract()
    {
        Console.WriteLine(""从数据库提取数据"");
    }
    
    protected override void Transform()
    {
        Console.WriteLine(""转换数据库数据格式"");
        Validate();
    }
    
    protected override void Load()
    {
        Console.WriteLine(""加载数据到数据仓库"");
    }
}

public class FileProcessor : DataProcessor
{
    protected override void Extract()
    {
        Console.WriteLine(""从文件读取数据"");
    }
    
    protected override void Transform()
    {
        Console.WriteLine(""转换文件数据格式"");
        Validate();
    }
    
    protected override void Load()
    {
        Console.WriteLine(""保存处理后的数据到文件"");
    }
}

// 使用示例
var dbProcessor = new DatabaseProcessor();
dbProcessor.Process();

var fileProcessor = new FileProcessor();
fileProcessor.Process();",
                    @"// 示例2: 饮料制作模板方法（咖啡和茶）
public abstract class BeverageMaker
{
    // 模板方法
    public void MakeBeverage()
    {
        BoilWater();
        Brew();
        PourInCup();
        AddCondiments();
        Console.WriteLine(""饮料制作完成"");
    }
    
    protected void BoilWater()
    {
        Console.WriteLine(""烧开水"");
    }
    
    protected abstract void Brew();
    
    protected void PourInCup()
    {
        Console.WriteLine(""倒入杯子"");
    }
    
    protected abstract void AddCondiments();
}

public class CoffeeMaker : BeverageMaker
{
    protected override void Brew()
    {
        Console.WriteLine(""冲泡咖啡"");
    }
    
    protected override void AddCondiments()
    {
        Console.WriteLine(""添加糖和牛奶"");
    }
}

public class TeaMaker : BeverageMaker
{
    protected override void Brew()
    {
        Console.WriteLine(""泡茶"");
    }
    
    protected override void AddCondiments()
    {
        Console.WriteLine(""添加柠檬"");
    }
}

// 使用示例
var coffeeMaker = new CoffeeMaker();
coffeeMaker.MakeBeverage();

var teaMaker = new TeaMaker();
teaMaker.MakeBeverage();",
                    @"// 示例3: 游戏流程模板方法（不同游戏类型）
public abstract class Game
{
    // 模板方法
    public void Play()
    {
        Initialize();
        StartPlay();
        EndPlay();
    }
    
    protected abstract void Initialize();
    protected abstract void StartPlay();
    protected abstract void EndPlay();
}

public class Chess : Game
{
    protected override void Initialize()
    {
        Console.WriteLine(""初始化棋盘"");
        Console.WriteLine(""放置棋子"");
    }
    
    protected override void StartPlay()
    {
        Console.WriteLine(""开始下棋"");
        Console.WriteLine(""玩家轮流走棋"");
    }
    
    protected override void EndPlay()
    {
        Console.WriteLine(""游戏结束"");
        Console.WriteLine(""判断胜负"");
    }
}

public class Football : Game
{
    protected override void Initialize()
    {
        Console.WriteLine(""准备场地"");
        Console.WriteLine(""分配队伍"");
    }
    
    protected override void StartPlay()
    {
        Console.WriteLine(""开始比赛"");
        Console.WriteLine(""进行90分钟比赛"");
    }
    
    protected override void EndPlay()
    {
        Console.WriteLine(""比赛结束"");
        Console.WriteLine(""统计比分"");
    }
}

// 使用示例
var chess = new Chess();
chess.Play();

var football = new Football();
football.Play();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: Data Processing Template Method (ETL Process)
public abstract class DataProcessor
{
    public void Process()
    {
        Extract();
        Transform();
        Load();
    }
    
    protected abstract void Extract();
    protected abstract void Transform();
    protected abstract void Load();
}

public class DatabaseProcessor : DataProcessor
{
    protected override void Extract()
    {
        Console.WriteLine(""Extract from database"");
    }
    
    protected override void Transform()
    {
        Console.WriteLine(""Transform data"");
    }
    
    protected override void Load()
    {
        Console.WriteLine(""Load to warehouse"");
    }
}

// Usage
var processor = new DatabaseProcessor();
processor.Process();",
                    @"// Example 2: Beverage Making Template Method (Coffee and Tea)
public abstract class BeverageMaker
{
    public void MakeBeverage()
    {
        BoilWater();
        Brew();
        PourInCup();
        AddCondiments();
    }
    
    protected void BoilWater()
    {
        Console.WriteLine(""Boil water"");
    }
    
    protected abstract void Brew();
    protected abstract void AddCondiments();
    
    protected void PourInCup()
    {
        Console.WriteLine(""Pour in cup"");
    }
}

public class CoffeeMaker : BeverageMaker
{
    protected override void Brew()
    {
        Console.WriteLine(""Brew coffee"");
    }
    
    protected override void AddCondiments()
    {
        Console.WriteLine(""Add sugar and milk"");
    }
}

// Usage
var maker = new CoffeeMaker();
maker.MakeBeverage();",
                    @"// Example 3: Game Template Method (Different Game Types)
public abstract class Game
{
    public void Play()
    {
        Initialize();
        StartPlay();
        EndPlay();
    }
    
    protected abstract void Initialize();
    protected abstract void StartPlay();
    protected abstract void EndPlay();
}

public class Chess : Game
{
    protected override void Initialize()
    {
        Console.WriteLine(""Initialize chess board"");
    }
    
    protected override void StartPlay()
    {
        Console.WriteLine(""Start playing chess"");
    }
    
    protected override void EndPlay()
    {
        Console.WriteLine(""End chess game"");
    }
}

// Usage
var game = new Chess();
game.Play();"
                }
            };
        }

        private DesignPattern CreateVisitorPattern()
        {
            return new DesignPattern
            {
                Id = "visitor", Name = "访问者模式", NameEn = "Visitor Pattern", Category = PatternCategory.Behavioral,
                Description = "访问者模式表示一个作用于某对象结构中的各元素的操作。",
                DescriptionEn = "The Visitor pattern represents an operation to be performed on elements of an object structure.",
                Function = "1. 定义新操作\n2. 不改变元素类\n3. 集中相关操作",
                FunctionEn = "1. Define new operations\n2. Don't change element classes\n3. Centralize related operations",
                LifeExample = "就像医生看病。不同医生对同一病人进行不同检查，病人不需要改变。",
                LifeExampleEn = "Like doctors examining patients. Different doctors perform different checks on same patient, patient doesn't change.",
                Examples = new List<string>
                {
                    @"// 示例1: 文件系统访问者（不同操作）
public interface IFileSystemElement
{
    void Accept(IFileSystemVisitor visitor);
}

public interface IFileSystemVisitor
{
    void VisitFile(File file);
    void VisitFolder(Folder folder);
}

public class File : IFileSystemElement
{
    public string Name { get; set; } = string.Empty;
    public long Size { get; set; }
    
    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.VisitFile(this);
    }
}

public class Folder : IFileSystemElement
{
    public string Name { get; set; } = string.Empty;
    private List<IFileSystemElement> _children = new List<IFileSystemElement>();
    
    public void Add(IFileSystemElement element)
    {
        _children.Add(element);
    }
    
    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.VisitFolder(this);
        foreach (var child in _children)
        {
            child.Accept(visitor);
        }
    }
}

public class SizeCalculatorVisitor : IFileSystemVisitor
{
    private long _totalSize = 0;
    
    public void VisitFile(File file)
    {
        _totalSize += file.Size;
        Console.WriteLine($""文件: {file.Name}, 大小: {file.Size} 字节"");
    }
    
    public void VisitFolder(Folder folder)
    {
        Console.WriteLine($""文件夹: {folder.Name}"");
    }
    
    public long GetTotalSize() => _totalSize;
}

public class FileCounterVisitor : IFileSystemVisitor
{
    private int _fileCount = 0;
    
    public void VisitFile(File file)
    {
        _fileCount++;
    }
    
    public void VisitFolder(Folder folder)
    {
        // 不计数文件夹
    }
    
    public int GetFileCount() => _fileCount;
}

// 使用示例
var folder = new Folder { Name = ""根目录"" };
var file1 = new File { Name = ""file1.txt"", Size = 1024 };
var file2 = new File { Name = ""file2.txt"", Size = 2048 };
folder.Add(file1);
folder.Add(file2);

var sizeVisitor = new SizeCalculatorVisitor();
folder.Accept(sizeVisitor);
Console.WriteLine($""总大小: {sizeVisitor.GetTotalSize()} 字节"");

var counterVisitor = new FileCounterVisitor();
folder.Accept(counterVisitor);
Console.WriteLine($""文件总数: {counterVisitor.GetFileCount()}"");",
                    @"// 示例2: 表达式访问者（计算和打印）
public interface IExpression
{
    void Accept(IExpressionVisitor visitor);
}

public interface IExpressionVisitor
{
    void VisitNumber(NumberExpression expr);
    void VisitAdd(AddExpression expr);
    void VisitSubtract(SubtractExpression expr);
}

public class NumberExpression : IExpression
{
    public int Value { get; set; }
    
    public void Accept(IExpressionVisitor visitor)
    {
        visitor.VisitNumber(this);
    }
}

public class AddExpression : IExpression
{
    public IExpression Left { get; set; } = null!;
    public IExpression Right { get; set; } = null!;
    
    public void Accept(IExpressionVisitor visitor)
    {
        visitor.VisitAdd(this);
    }
}

public class SubtractExpression : IExpression
{
    public IExpression Left { get; set; } = null!;
    public IExpression Right { get; set; } = null!;
    
    public void Accept(IExpressionVisitor visitor)
    {
        visitor.VisitSubtract(this);
    }
}

public class CalculateVisitor : IExpressionVisitor
{
    private int _result = 0;
    
    public void VisitNumber(NumberExpression expr)
    {
        _result = expr.Value;
    }
    
    public void VisitAdd(AddExpression expr)
    {
        expr.Left.Accept(this);
        int left = _result;
        expr.Right.Accept(this);
        int right = _result;
        _result = left + right;
    }
    
    public void VisitSubtract(SubtractExpression expr)
    {
        expr.Left.Accept(this);
        int left = _result;
        expr.Right.Accept(this);
        int right = _result;
        _result = left - right;
    }
    
    public int GetResult() => _result;
}

public class PrintVisitor : IExpressionVisitor
{
    private string _output = string.Empty;
    
    public void VisitNumber(NumberExpression expr)
    {
        _output = expr.Value.ToString();
    }
    
    public void VisitAdd(AddExpression expr)
    {
        expr.Left.Accept(this);
        string left = _output;
        expr.Right.Accept(this);
        string right = _output;
        _output = $""({left} + {right})"";
    }
    
    public void VisitSubtract(SubtractExpression expr)
    {
        expr.Left.Accept(this);
        string left = _output;
        expr.Right.Accept(this);
        string right = _output;
        _output = $""({left} - {right})"";
    }
    
    public string GetOutput() => _output;
}

// 使用示例：计算 (10 + 5) - 3
var expr = new SubtractExpression
{
    Left = new AddExpression
    {
        Left = new NumberExpression { Value = 10 },
        Right = new NumberExpression { Value = 5 }
    },
    Right = new NumberExpression { Value = 3 }
};

var calcVisitor = new CalculateVisitor();
expr.Accept(calcVisitor);
Console.WriteLine($""计算结果: {calcVisitor.GetResult()}"");

var printVisitor = new PrintVisitor();
expr.Accept(printVisitor);
Console.WriteLine($""表达式: {printVisitor.GetOutput()}"");",
                    @"// 示例3: 员工访问者（不同部门操作）
public interface IEmployee
{
    void Accept(IEmployeeVisitor visitor);
}

public interface IEmployeeVisitor
{
    void VisitDeveloper(Developer developer);
    void VisitManager(Manager manager);
    void VisitDesigner(Designer designer);
}

public class Developer : IEmployee
{
    public string Name { get; set; } = string.Empty;
    public int LinesOfCode { get; set; }
    
    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.VisitDeveloper(this);
    }
}

public class Manager : IEmployee
{
    public string Name { get; set; } = string.Empty;
    public int TeamSize { get; set; }
    
    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.VisitManager(this);
    }
}

public class Designer : IEmployee
{
    public string Name { get; set; } = string.Empty;
    public int DesignCount { get; set; }
    
    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.VisitDesigner(this);
    }
}

public class SalaryCalculatorVisitor : IEmployeeVisitor
{
    private decimal _totalSalary = 0;
    
    public void VisitDeveloper(Developer developer)
    {
        decimal salary = 10000 + developer.LinesOfCode * 0.1m;
        _totalSalary += salary;
        Console.WriteLine($""{developer.Name} (开发者) 薪资: {salary:C}"");
    }
    
    public void VisitManager(Manager manager)
    {
        decimal salary = 20000 + manager.TeamSize * 1000m;
        _totalSalary += salary;
        Console.WriteLine($""{manager.Name} (经理) 薪资: {salary:C}"");
    }
    
    public void VisitDesigner(Designer designer)
    {
        decimal salary = 12000 + designer.DesignCount * 500m;
        _totalSalary += salary;
        Console.WriteLine($""{designer.Name} (设计师) 薪资: {salary:C}"");
    }
    
    public decimal GetTotalSalary() => _totalSalary;
}

public class ReportGeneratorVisitor : IEmployeeVisitor
{
    private List<string> _report = new List<string>();
    
    public void VisitDeveloper(Developer developer)
    {
        _report.Add($""开发者: {developer.Name}, 代码行数: {developer.LinesOfCode}"");
    }
    
    public void VisitManager(Manager manager)
    {
        _report.Add($""经理: {manager.Name}, 团队大小: {manager.TeamSize}"");
    }
    
    public void VisitDesigner(Designer designer)
    {
        _report.Add($""设计师: {designer.Name}, 设计数量: {designer.DesignCount}"");
    }
    
    public void PrintReport()
    {
        Console.WriteLine(""=== 员工报告 === "");
        foreach (var line in _report)
        {
            Console.WriteLine(line);
        }
        Console.WriteLine(""================"");
    }
}

// 使用示例
var employees = new List<IEmployee>
{
    new Developer { Name = ""张三"", LinesOfCode = 5000 },
    new Manager { Name = ""李四"", TeamSize = 5 },
    new Designer { Name = ""王五"", DesignCount = 10 }
};

var salaryVisitor = new SalaryCalculatorVisitor();
foreach (var emp in employees)
{
    emp.Accept(salaryVisitor);
}
Console.WriteLine($""总薪资: {salaryVisitor.GetTotalSalary():C}"");

var reportVisitor = new ReportGeneratorVisitor();
foreach (var emp in employees)
{
    emp.Accept(reportVisitor);
}
reportVisitor.PrintReport();"
                },
                ExamplesEn = new List<string>
                {
                    @"// Example 1: File System Visitor (Different Operations)
public interface IFileSystemElement
{
    void Accept(IFileSystemVisitor visitor);
}

public interface IFileSystemVisitor
{
    void VisitFile(File file);
    void VisitFolder(Folder folder);
}

public class File : IFileSystemElement
{
    public string Name { get; set; } = string.Empty;
    public long Size { get; set; }
    
    public void Accept(IFileSystemVisitor visitor)
    {
        visitor.VisitFile(this);
    }
}

public class SizeCalculatorVisitor : IFileSystemVisitor
{
    private long _totalSize = 0;
    
    public void VisitFile(File file)
    {
        _totalSize += file.Size;
    }
    
    public void VisitFolder(Folder folder)
    {
        // Process folder
    }
    
    public long GetTotalSize() => _totalSize;
}

// Usage
var file = new File { Name = ""test.txt"", Size = 1024 };
var visitor = new SizeCalculatorVisitor();
file.Accept(visitor);",
                    @"// Example 2: Expression Visitor (Calculate and Print)
public interface IExpression
{
    void Accept(IExpressionVisitor visitor);
}

public interface IExpressionVisitor
{
    void VisitNumber(NumberExpression expr);
    void VisitAdd(AddExpression expr);
}

public class NumberExpression : IExpression
{
    public int Value { get; set; }
    
    public void Accept(IExpressionVisitor visitor)
    {
        visitor.VisitNumber(this);
    }
}

public class CalculateVisitor : IExpressionVisitor
{
    private int _result = 0;
    
    public void VisitNumber(NumberExpression expr)
    {
        _result = expr.Value;
    }
    
    public void VisitAdd(AddExpression expr)
    {
        // Calculate addition
    }
    
    public int GetResult() => _result;
}

// Usage
var expr = new NumberExpression { Value = 10 };
var visitor = new CalculateVisitor();
expr.Accept(visitor);",
                    @"// Example 3: Employee Visitor (Different Department Operations)
public interface IEmployee
{
    void Accept(IEmployeeVisitor visitor);
}

public interface IEmployeeVisitor
{
    void VisitDeveloper(Developer developer);
}

public class Developer : IEmployee
{
    public string Name { get; set; } = string.Empty;
    
    public void Accept(IEmployeeVisitor visitor)
    {
        visitor.VisitDeveloper(this);
    }
}

public class SalaryCalculatorVisitor : IEmployeeVisitor
{
    public void VisitDeveloper(Developer developer)
    {
        Console.WriteLine($""Calculate salary for {developer.Name}"");
    }
}

// Usage
var developer = new Developer { Name = ""John"" };
var visitor = new SalaryCalculatorVisitor();
developer.Accept(visitor);"
                }
            };
        }
    }
}
