using System;
using System.Collections.Generic;

namespace PetkomToIdeSoftIntegrationService
{
    public class Example
    {
        public int id { get; set; }
        public string name { get; set; }
        public string slug { get; set; }
        public string fullName { get; set; }
        public string sku { get; set; }
        public string barcode { get; set; }
        public double price1 { get; set; }
        public int? warranty { get; set; }
        public int? tax { get; set; }
        public double stockAmount { get; set; }
        public double volumetricWeight { get; set; }
        public double buyingPrice { get; set; }
        public string stockTypeLabel { get; set; }
        public double discount { get; set; }
        public int discountType { get; set; }
        public double moneyOrderDiscount { get; set; }
        public int status { get; set; }
        public int taxIncluded { get; set; }
        public string distributor { get; set; }
        public int isGifted { get; set; }
        public string gift { get; set; }
        public int customShippingDisabled { get; set; }
        public double customShippingCost { get; set; }
        public string marketPriceDetail { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
        public string metaKeywords { get; set; }
        public string metaDescription { get; set; }
        public string pageTitle { get; set; }
        public int? hasOption { get; set; }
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
        public Brand brand { get; set; }
        public Currency currency { get; set; }
        public Parent parent { get; set; }
        public object countdown { get; set; }
        public IList<Price> prices { get; set; }
        public IList<Image> images { get; set; }
        public IList<Detail> details { get; set; }
        public IList<ProductToCategory> productToCategories { get; set; }
    }


    public class ResponseProduct
    {
        public int id { get; set; }
    }
}