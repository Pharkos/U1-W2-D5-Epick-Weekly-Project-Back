using System;



namespace U1_W2_D5_Epick_Weekly_Project_Back.Models
{
    public class ProductViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public int Price { get; set; }

        public string Description { get; set; }

        public string CoverImageUrl { get; set; }

        public string ExtraImageUrl1 { get; set; }

        public string ExtraImageUrl2
        {
            get; set;




        }
    }
}
