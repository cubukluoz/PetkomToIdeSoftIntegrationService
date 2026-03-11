using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class ProductCategory
    {
        public string sortOrder { get; set; }
        public Product product { get; set; }
        public Categoriess category { get; set; }

    }

    public class Product
    {
        public int id { get; set; }

    }

    public class Categoriess
    {
        public int id { get; set; }

    }

    public class Products
    {
        public int id { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
        public string fullName { get; set; }
        public string sku { get; set; }
        public string barcode { get; set; }
        public double price1 { get; set; }
        public int warranty { get; set; }
        public int tax { get; set; }
        public int stockAmount { get; set; }
        public int volumetricWeight { get; set; }
        public double buyingPrice { get; set; }
        public string stockTypeLabel { get; set; }
        public double discount { get; set; }
        public int discountType { get; set; }
        public int moneyOrderDiscount { get; set; }
        public int status { get; set; }
        public int taxIncluded { get; set; }
        public string distributor { get; set; }
        public int isGifted { get; set; }
        public string gift { get; set; }
        public int customShippingDisabled { get; set; }
        public int customShippingCost { get; set; }
        public int marketPriceDetail { get; set; }
        public string metaKeywords { get; set; }
        public string metaDescription { get; set; }
        public string pageTitle { get; set; }
        public int hasOption { get; set; }
        public string shortDetails { get; set; }
        public string searchKeywords { get; set; }
        public string installmentThreshold { get; set; }
        public object homeSortOrder { get; set; }
        public object popularSortOrder { get; set; }
        public object brandSortOrder { get; set; }
        public object featuredSortOrder { get; set; }
        public object campaignedSortOrder { get; set; }
        public object newSortOrder { get; set; }
        public object discountedSortOrder { get; set; }
        public ProductBrand brand { get; set; }
        public ProductCurrency currency { get; set; }
        public ProductParent parent { get; set; }

    }

    public class ProductBrand
    {
        public int id { get; set; }
    }


    public class ProductCurrency
    {
        public int id { get; set; }
    }

    public class ProductParent
    {
        public int id { get; set; }
    }
}
