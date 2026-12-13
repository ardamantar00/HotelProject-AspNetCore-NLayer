using System;

namespace HotelProject.WebUI.Dtos.Contact
{
    public class ResultContactDto
    {
        public string Name { get; set; }
        public string Mail { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
    }
}
