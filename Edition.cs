namespace App1
{
    // Клас для представлення книги в каталозі
    public class Edition
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int Year { get; set; }
        public string ISBN { get; set; } = string.Empty;
    }
}