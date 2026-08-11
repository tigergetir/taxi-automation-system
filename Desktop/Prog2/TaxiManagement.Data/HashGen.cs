using System;
class Program {
    static void Main() {
        string hash = BCrypt.Net.BCrypt.HashPassword("admin123");
        Console.WriteLine("HASH:" + hash);
    }
}
