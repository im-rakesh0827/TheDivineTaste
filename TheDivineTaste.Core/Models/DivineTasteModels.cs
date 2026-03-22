namespace TheDivineTaste.Core.Models
{

    public class AboutInfo
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class AboutUsModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; }
    }

    public class Booking
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public int People { get; set; }
        public string? Message { get; set; }
        public int IsApproved { get; set; }
    }

    public class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
    }


    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }
    }

    public class SpecialMenuItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string TabKey { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }


    public class EventItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string PriceText { get; set; }
        public string SubTitle { get; set; }
        public string Description { get; set; }
        public string Points { get; set; }  
        public string ImageUrl { get; set; }
    }


    public class Testimonial
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string ImageUrl { get; set; }
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
    }



    public class Chef
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string ImageUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string FacebookUrl { get; set; }
        public string InstagramUrl { get; set; }
        public string LinkedinUrl { get; set; }
    }


    public class GalleryItem
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string ImageUrl { get; set; } = "";
        public int DisplayOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
