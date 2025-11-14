using System;
using U1_W2_D5_Epick_Weekly_Project_Back.Models;

namespace U1_W2_D5_Epick_Weekly_Project_Back.ProductRepository
{
    public class ProductsRepository
    {

        public static List<ProductViewModel> Products { get; } = new List<ProductViewModel>
        {

            new ProductViewModel
            {

                Id =  Guid.NewGuid(), Name = "Blue Runner" , Price = 84 , Description = "Comfortable Running Shoes " ,
                CoverImageUrl = "https://images.pexels.com/photos/5741289/pexels-photo-5741289.jpeg" ,
                ExtraImageUrl1 = "https://images.pexels.com/photos/415261/pexels-photo-415261.jpeg",

                ExtraImageUrl2 = "https://images.pexels.com/photos/415261/pexels-photo-415261.jpeg",


            },

            new ProductViewModel {
            Id = Guid.NewGuid(), Name = "Red Sprint", Price = 97 , Description = "Lightweight sprint shoes",
            CoverImageUrl = "https://images.pexels.com/photos/1040427/pexels-photo-1040427.jpeg", 
            ExtraImageUrl1 = "https://images.pexels.com/photos/601177/pexels-photo-601177.jpeg", 
                
            ExtraImageUrl2 = "https://images.pexels.com/photos/415261/pexels-photo-415261.jpeg" },
            
            
            new ProductViewModel {
            Id = Guid.NewGuid(), Name = "Green Flex", Price = 72, Description = "Flexible casual shoes",
            CoverImageUrl = "https://images.pexels.com/photos/1693115/pexels-photo-1693115.jpeg", 
                ExtraImageUrl1 = "https://images.pexels.com/photos/267202/pexels-photo-267202.jpeg", 
                ExtraImageUrl2 = "https://images.pexels.com/photos/1522381/pexels-photo-1522381.jpeg" }


        };


    }
}
