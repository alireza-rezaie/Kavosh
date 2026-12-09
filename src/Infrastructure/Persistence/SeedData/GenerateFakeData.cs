//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Infrastructure.Persistence.Context;
//using Domain.Entities.ProductEntity;


//namespace Infrastructure.Persistence.SeedData;

//public class GenerateFakeData
//    {
//        public static async Task SeedDataAsync(ApplicationDbContext context,ILoggerFactory loggerFactory) 
//        {
//			try
//			{
//            if (!await context.ProductBrand.AnyAsync())
//            {
//                var brands = new List<ProductBrand>()
//                {
//                    new()
//                    {
//                        Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                        Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                        Title = "Brand1"

//                    },
//                    new()
//                    {
//                        Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                        Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                        Title = "Brand2"

//                    }
//                };
//                await context.ProductBrand.AddRangeAsync(brands);
//                await context.SaveChangesAsync();
//            }
//            if (!await context.ProductType.AnyAsync())
//            {
//                var types = new List<ProductType>()
//                {
//                    new()
//                    { 
//                        Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                        Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                        Title = "Brand1"
//                    }

//                };
//                await context.ProductType.AddRangeAsync(types);
//                await context.SaveChangesAsync();
//            }
//            if (!await context.Products.AnyAsync())
//                 {
//                //TODO Picture Url
//                    var products = new List<Product>()
//                    {
//                        new()
//                        {
//                            Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                            Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                            PictureUrl = "image.jpeg",
//                            Price = 15000,
//                            Title = "Product 1",
//                            ProductBrandId = 1 ,
//                            ProductTypeId = 1 ,
//                        },
//                         new()
//                        {
//                            Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                            Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                            PictureUrl = "image.jpeg",
//                            Price = 15000,
//                            Title = "Product 2",
//                            ProductBrandId = 1 ,
//                            ProductTypeId = 1 ,
//                        },
//                          new()
//                        {
//                            Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                            Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                            PictureUrl = "image.jpeg",
//                            Price = 15000,
//                            Title = "Product 3",
//                            ProductBrandId = 1 ,
//                            ProductTypeId = 1 ,
//                        },
//                           new()
//                        {
//                            Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                            Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                            PictureUrl = "image.jpeg",
//                            Price = 15000,
//                            Title = "Product 4",
//                            ProductBrandId = 1 ,
//                            ProductTypeId = 1 ,
//                        },
//                            new()
//                        {
//                            Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                            Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                            PictureUrl = "image.jpeg",
//                            Price = 15000,
//                            Title = "Product 5",
//                            ProductBrandId = 1 ,
//                            ProductTypeId = 1 ,
//                        },
//                             new()
//                        {
//                            Description = "Fuguit ad Culpa ad dolor est tempor esse destrunt amet duis , Ammet Nulla ess vulupdate . minim ",
//                            Summary = "Velit ea do esst et et irore magna.Fuguit sit prident do irure nisi cupidatat",
//                            PictureUrl = "image.jpeg",
//                            Price = 15000,
//                            Title = "Product 6",
//                            ProductBrandId = 1 ,
//                            ProductTypeId = 1 ,
//                        }
//                    };
//                await context.Products.AddRangeAsync(products);
//                await context.SaveChangesAsync();
//                 }
                 

//        }
//			catch (Exception e)
//			{
//				var logger = loggerFactory.CreateLogger<GenerateFakeData>();
//                logger.LogError(e,"Error In Seed Data");
//            }
//        }
//    }

