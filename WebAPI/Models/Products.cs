namespace webapi.Models
{
    public class Products {

        public int Id {get; set;}
        public string Name {get; set;} = "";
        public string Brand {get; set;} = "";
     
        public string Category {get; set;} = "";
        public decimal Price {get; set;} = 0;
        public string Description {get; set;} = "";
        public DateTime CreateAt {get; set;}
    }
}