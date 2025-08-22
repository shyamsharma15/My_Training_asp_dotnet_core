using System.ComponentModel.DataAnnotations.Schema;

namespace coreRazorApp.Models
{   //Poco - plain old classic run time object
    public class Product
    {
        public int Id { get; set; }    
        public string Name { get; set; }    

        [ForeignKey("categ")]

        public int categId { get; set; } 

        public Category categ { get; set; }
    }
}
