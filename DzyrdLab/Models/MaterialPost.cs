namespace DzyrdLab.Models
{
    public class MaterialPost
    {
        public string Id { get; set; } = Guid.NewGuid().ToString("N");
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Type { get; set; } = "lesson";   // lesson | worksheet | presentation | game
        public string Grade { get; set; } = "middle";  // preschool | primary | middle | high
        public string Topic { get; set; } = "Лексика";
        public string AuthorEmail { get; set; } = "";  // для «Мои материалы»
        public string AuthorName { get; set; } = "";
        public string FileName { get; set; } = "";     // файл в wwwroot/uploads
        public string Added { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
    }
}
