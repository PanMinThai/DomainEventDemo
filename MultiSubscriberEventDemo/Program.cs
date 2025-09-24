using System.Text;

class MessagePublisher
{
    // Khai báo 1 event, dùng delegate chuẩn EventHandler<T>
    public event EventHandler<string>? MessageSent;

    // Hàm phát sự kiện
    public void SendMessage(string message)
    {
        Console.WriteLine($"[Publisher] Gửi tin nhắn: {message}");

        if (MessageSent != null)
        {
            foreach (Delegate subscriber in MessageSent.GetInvocationList())
            {
                try
                {
                    subscriber.DynamicInvoke(this, message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Lỗi ở subscriber {subscriber.Method.Name}: {ex.Message}");
                }
            }
        }
    }
}
class ServiceA
{
    public void HandleMessage(object? sender, string message)
    {
        Console.WriteLine($"[ServiceA] Nhận: {message.ToUpper()}");
    }
}

class ServiceB
{
    public void HandleMessage(object? sender, string message)
    {
        Console.WriteLine($"[ServiceB] Nhận: {message.ToLower()}");
    }
}

class ServiceC
{
    public void HandleMessage(object? sender, string message)
    {
        Console.WriteLine($"[ServiceC] Nhận và xử lý...");
        throw new Exception("Mô phỏng lỗi trong ServiceC");
    }
}

class Program
{
    static void Main()
    {

        Console.OutputEncoding = Encoding.UTF8;
        var publisher = new MessagePublisher();
        var serviceA = new ServiceA();
        var serviceB = new ServiceB();
        var serviceC = new ServiceC();

        publisher.MessageSent += serviceA.HandleMessage;
        publisher.MessageSent += serviceB.HandleMessage;
        publisher.MessageSent += serviceC.HandleMessage;

        publisher.SendMessage("Xin chào Event nhiều subscriber!");

        publisher.MessageSent -= serviceC.HandleMessage;

        Console.WriteLine("\n--- Sau khi gỡ ServiceC ---");
        publisher.SendMessage("Test lần 2");

        Console.ReadKey();
    }
}