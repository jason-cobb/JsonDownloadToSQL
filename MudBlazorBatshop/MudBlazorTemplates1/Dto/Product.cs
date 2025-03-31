namespace Batshop.Dto
{
    public class Product
    {
        public long ProductId { get; set; }
        public int Length { get; set; }
        //28, 29, 30, 31, 32
        public int? Weight { get; set; }
        //-10, -11, -12, -9
        public double? Price { get; set; }
        // 325, 399, 449
        //[Display(Name = "Brand Name")]
        public string? Manufacture { get; set; }
        // Louisville Slugger, Easton, Rawlings
       // [Display(Name = "Bat Models")]
        public string? ModelName { get; set; }
        //Louisville Slugger Meta, LXT and Xeno - Easton Ghost and Fire Fly, and Rawlings Mantra
        public string? DescriptionHtml { get; set; }
    }
}
