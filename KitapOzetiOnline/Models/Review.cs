namespace KitapOzetiOnline.Models
{
    public class Review
    {
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book? Book { get; set; }

        public string AuthorName { get; set; } = "";
        public string Text { get; set; } = "";
    }
}
