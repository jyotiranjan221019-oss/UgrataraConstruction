using System.ComponentModel.DataAnnotations;

namespace UgrataraConstruction.Models
{
    
    public class Contact
    {
        public int Id { get; set; }

        public string YourName { get; set; }

        public string YourEmail { get; set; }

        public string Subject { get; set; }

        public string YourMessage { get; set; }
    }
   
    
}
