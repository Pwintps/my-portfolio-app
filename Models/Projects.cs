namespace MyPortfolio.Models
{
    public class Pj
    {
        public string Title { get; set; }
        public List<string> Technologies { get; set; }
        public List<string> Description { get; set; }
    }

    public class Experience
    {
        public string Company { get; set; }
        public string Role { get; set; }
        public string Period { get; set; }
        public List<string> Responsibilities { get; set; }
        public List<string> Technologies { get; set; }
    }
    public class ContactFormModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
    }

}
