//using Newtonsoft.Json;
//using HtmlAgilityPack;
//using MyClass;
//public class Fruit
//{
//    public string? Name { get; set; }
//    public int Quantity { get; set; }
//}
//static async Task Main(string[] args)
//{
//    Person2 anton = new Person2("Anton");
//    anton.Print();
//    Console.WriteLine("\n=== Работа с JSON ===");
//    Fruit apple = new() { Name = "Яблоко", Quantity = 5 };
//    string json = JsonConvert.SerializeObject(apple);
//    Console.WriteLine("В JSON: " + json);
//    var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
//    Console.WriteLine($"Объект: {deserialized?.Name} – {deserialized?.Quantity} шт.");
//    await ParseHtmlAsync();
//    DemonstrateDelegates();
//    DemonstrateEvents();
//    SmartHomeDemo();
//}

//static async Task ParseHtmlAsync()
//{
//    Console.WriteLine("\n=== Парсинг HTML ===");
//    Console.Write("Введите URL сайта: ");
//    string? url = Console.ReadLine();

//    if (!string.IsNullOrWhiteSpace(url))
//    {
//        try
//        {
//            HttpClient client = new HttpClient();
//            string html = await client.GetStringAsync(url);

//            HtmlDocument doc = new HtmlDocument();
//            doc.LoadHtml(html);

//            var titleNode = doc.DocumentNode.SelectSingleNode("//title");

//            if (titleNode != null)
//            {
//                Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
//            }
//            else
//            {
//                Console.WriteLine("Заголовок страницы не найден");
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Ошибка: " + ex.Message);
//        }
//    }
//    else
//    {
//        Console.WriteLine("URL не может быть пустым.");
//    }
//}
//static void DemonstrateNull()
//{
//    Console.WriteLine("\n=== Работа с null ===");
//    string nonNullableName = "Ария";
//    string? nullableName = null;
//    Console.WriteLine($"nonNullableName: {nonNullableName}");
//    Console.WriteLine($"nullableName: {nullableName?.Length}");
//    string? text = null;
//    Console.WriteLine($"text?.Length: {text?.Length}");
//    string result = nullableName ?? "Default";
//    Console.WriteLine($"null объединение: {result}");
//    int? nullableInt = null;
//    int? val = 22;
//    Console.WriteLine($"nullableInt: {nullableInt}");
//    Console.WriteLine($"val: {val}");
//    string? userName = GetUserName(2);
//    Console.WriteLine($"Имя пользователя: {userName?.ToUpper()}");
//    List<string?> names = new() { "Anna", null, "Bob" };
//    foreach (var name in names)
//    {
//        Console.WriteLine($"Длина имени: {name?.Length ?? 0}");
//    }
//    int? number = null;
//    Console.WriteLine($"GetValueOrDefault(): {number.GetValueOrDefault()}");
//    Console.WriteLine($"GetValueOrDefault(10): {number.GetValueOrDefault(10)}");

//    number = 15;
//    Console.WriteLine($"GetValueOrDefault(): {number.GetValueOrDefault()}");
//    Console.WriteLine($"GetValueOrDefault(10): {number.GetValueOrDefault(10)}");
//}

//static string? GetUserName(int id)
//{
//    return id == 1 ? "Alice" : null;
//}
// Объявление делегатов
//public delegate void MessageHandler(string text);
//public delegate void NumberHandler(int number);
//static void DemonstrateDelegates()
//{
//    Console.WriteLine("\n=== Делегаты ===");
//    MessageHandler handler = ShowMessage;
//    handler("Привет, мир!");
//    NumberHandler numberHandler = Double;
//    numberHandler += Square;
//    numberHandler(5);
//}

//static void ShowMessage(string message)
//{
//    Console.WriteLine($"Сообщение: {message}");
//}

//static void Double(int num) => Console.WriteLine($"Удвоено: {num * 2}");

//static void Square(int num) => Console.WriteLine($"Квадрат: {num * num}");
//using System.Numerics;
//static void DemonstrateEvents()
//{
//    Console.WriteLine("\n=== События ===");

//    Player player = new Player();
//    player.OnDeath += () => Console.WriteLine("Враги празднуют победу!");
//    player.OnDeath += ShowGameOver;
//    player.TakeDamage(50);
//    player.TakeDamage(60); 
//}
//static void ShowGameOver() => Console.WriteLine("GAME OVER");
//static void SmartHomeDemo()
//{
//    Console.WriteLine("\n=== Умный дом ===");
//    var tempSensor = new TemperatureSensor();
//    var motionSensor = new MotionSensor();
//    var smartLight = new SmartLight();
//    tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
//    motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
//    motionSensor.OnMotionDetected += smartLight.TurnOn;
//    Console.WriteLine("=== Симуляция умного дома ===");
//    tempSensor.CheckTemperature(15); 
//    tempSensor.CheckTemperature(35); 
//    motionSensor.DetectMotion(false); 
//    motionSensor.DetectMotion(true);  
//    Thread.Sleep(2000);
//    smartLight.TurnOff();
//    Console.WriteLine("\n--- Дополнительная симуляция ---");
//    tempSensor.CheckTemperature(40);
//    motionSensor.DetectMotion(true);
//    Thread.Sleep(1000);
//    smartLight.TurnOff();
//}