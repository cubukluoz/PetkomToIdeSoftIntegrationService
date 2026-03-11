using Dapper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    class Program
    {


        public static string DownloadInvoicePath = Environment.CurrentDirectory + "\\images\\";

        public static string logUrl = Environment.CurrentDirectory;
        //public static string logUrl = @"c:\\Entegrasyon\";
        public static string url { get; set; }
        public static Token token { get; set; }


        static void Main(string[] args)
        {

            IdeaSoftAutOperations autOp = new IdeaSoftAutOperations();
            IdeaSoftStokOperations ideaOp = new IdeaSoftStokOperations();
            StokOperations stokOp = new StokOperations();
            ApiOperations apiOp = new ApiOperations();

            //PetkomImageUpdate();
            // UpdateAll(autOp, ideaOp, stokOp);
            UpdateChange(autOp, ideaOp, stokOp);
            //UpdateChangeV2(autOp, ideaOp, stokOp);
            //GetStockCart(autOp, ideaOp, stokOp);
            //GetStockCartSend(autOp, ideaOp, stokOp);
            //Console.WriteLine("İşlem tamamlandı");
            //Console.ReadKey();
        }

        private static void UpdateAll(IdeaSoftAutOperations autOp, IdeaSoftStokOperations ideaOp, StokOperations stokOp)
        {
            url = logUrl + "\\" + DateTime.Today.ToString("ddMMyyyy") + "log.txt";

            try
            {
                string autJson = Environment.CurrentDirectory + "\\aut.json";
                //string autJson = "c:\\Entegrasyon\\aut.json";
                if (!File.Exists(autJson))
                {
                    Console.WriteLine("Dosya bulunamadı.");
                    Console.ReadLine();
                    return;
                }

                if (!File.Exists(url))
                {
                    using (StreamWriter sw = File.CreateText(url))
                    {
                        sw.WriteLine("-----------------------------------------------------");
                    }
                }


                string aut = System.IO.File.ReadAllText(autJson);

                token = JsonConvert.DeserializeObject<Token>(aut);

                TokenPost post = new TokenPost();
                post.client_id = AppSettings.clientId;
                post.client_secret = AppSettings.clientSecret;
                post.grant_type = AppSettings.grant_type;
                post.refresh_token = token.refresh_token;
                if (token.son_kullanim_tarih > DateTime.Now)
                {
                    token = autOp.GetToken(post);
                    if (token != null)
                    {
                        token.tarih = DateTime.Now;
                        token.son_kullanim_tarih = token.tarih.AddHours(23);
                    }
                    string autToken = JsonConvert.SerializeObject(token);

                    File.WriteAllText(autJson, autToken);
                }

                ideaOp.GetStockList();
                if (ideaOp.stockList == null)
                {
                    writeLog(" Sonuç... " + " Hata ürün listesi çekilemedi" + DateTime.Now);
                    return;
                }
                int count = ideaOp.stockList.Count;
                foreach (var item in ideaOp.stockList)
                {
                    //Thread.Sleep(1000);
                    var stoks = stokOp.getStokList(item.sku);

                    if (stoks == null)
                    {

                        Console.WriteLine(item.sku + " kodlu ürün bulunamadı....");
                        continue;

                    }
                    if (stoks.stok_ozelkod1 != null)
                    {
                        if (stoks.stok_ozelkod1.Trim() != "S")
                        {
                            item.status = 0;
                        }
                        else
                        {
                            item.status = 1;
                        }
                    }
                    else
                        item.status = 0;

                    item.price1 = Convert.ToDouble(stoks.stok_fiyati1);
                    item.buyingPrice = Convert.ToDouble(stoks.stok_fiyati1);
                    item.fullName = stoks.stok_cinsi1.Trim();
                    item.name = stoks.stok_cinsi1.Trim();
                    if (stoks.stok_birim1.Trim().Equals("ADET"))
                    {
                        item.stockTypeLabel = "Piece";
                    }
                    else if (stoks.stok_birim1.Trim().Equals("KG"))
                    {
                        item.stockTypeLabel = "kg";
                    }
                    item.tax = stoks.stok_satis_kdv;
                    var response = ideaOp.PutStockList(item);
                    var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);


                    if (productss != null)
                        if (productss.id != 0)
                        {
                            Console.WriteLine(count + " " + item.sku.Trim() + " Sonuç... " + "başarılı");
                            writeLog(count + " Sonuç... " + " Başarılı " + item.sku + " " + DateTime.Now);
                        }
                        else
                        {
                            Console.WriteLine(count + " " + item.sku.Trim() + " Sonuç... " + "hatalı");
                            writeLog(count + " Sonuç... " + " hatalı " + item.sku + " " + DateTime.Now);
                        }
                    else
                    {
                        Console.WriteLine(count + " " + item.sku.Trim() + " Sonuç... " + "hatalı");
                        writeLog(count + " Sonuç... " + " hatalı " + item.sku + " " + DateTime.Now);
                    }
                    count--;


                    var categoryList = ideaOp.GetCategories("https://camlicasupermarket.myideasoft.com/api/categories", Program.token.access_token);

                    var category = (from f in categoryList
                                    where f.distributorCode == stoks.stok_grupkod.Trim()
                                    select f).FirstOrDefault();

                    if (category == null)
                        continue;

                    foreach (var itemCat in item.productToCategories)
                    {
                        if (category.id != itemCat.category.id)
                        {
                            ProductCategory productCategory = new ProductCategory();
                            productCategory.category = new Categoriess();
                            productCategory.product = new Product();
                            productCategory.category.id = category.id;
                            productCategory.product.id = item.id;

                            ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com//api/product_to_categories", productCategory);

                        }
                    }

                }



            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                Console.ReadLine();

            }
        }

        private static void UpdateChange(IdeaSoftAutOperations autOp, IdeaSoftStokOperations ideaOp, StokOperations stokOp)
        {
            url = logUrl + "\\" + DateTime.Today.ToString("ddMMyyyy") + "log.txt";
            try
            {
                string autJson = Environment.CurrentDirectory + "\\aut.json";
                //string autJson = "c:\\Entegrasyon\\aut.json";
                if (!File.Exists(autJson))
                {
                    Console.WriteLine("Dosya bulunamadı.");
                    Console.ReadLine();
                    return;
                }

                if (!File.Exists(url))
                {
                    using (StreamWriter sw = File.CreateText(url))
                    {
                        sw.WriteLine("-----------------------------------------------------");
                    }
                }


                string aut = System.IO.File.ReadAllText(autJson);

                token = JsonConvert.DeserializeObject<Token>(aut);

                TokenPost post = new TokenPost();
                post.client_id = AppSettings.clientId;
                post.client_secret = AppSettings.clientSecret;
                post.grant_type = AppSettings.grant_type;
                post.refresh_token = token.refresh_token;
                Console.WriteLine("Token Kontrol Ediliyor");
                if (token.son_kullanim_tarih < DateTime.Now)
                {
                    Console.WriteLine("Token son kullanım geçmiş yeni token alınıyor");
                    if (string.IsNullOrEmpty(post.refresh_token))
                    {
                        Console.WriteLine("Token ulaşılamadı.....");
                        Console.ReadKey();
                        return;
                    }

                    token = autOp.GetToken2(post);
                    if (token != null)
                    {
                        token.tarih = DateTime.Now;
                        token.son_kullanim_tarih = token.tarih.AddHours(23);
                    }
                    string autToken = JsonConvert.SerializeObject(token);

                    File.WriteAllText(autJson, autToken);
                    Console.WriteLine("Yeni token alındı");
                }

                //Console.WriteLine("Kategoriler çekiliyor...");

                Console.WriteLine(MyDatabase.Db.ConnectionString);

                var categoryList = ideaOp.GetCategories("https://camlicasupermarket.myideasoft.com/api/categories", Program.token.access_token);

                int indexX = 1;
                Console.WriteLine("Kategoriler kontrol ediliyor");
                var streyon = stokOp.GetReyon();
                if (streyon != null)
                {

                    foreach (var item in streyon)
                    {
                        Console.WriteLine(item.reyon_adi +" kontrol ediliyor");

                        var category = (from f in categoryList
                                        where f.distributorCode == item.reyon_kod.Trim()
                                        select f).FirstOrDefault();

                        if (category == null)
                        {
                            Categories categories = new Categories();
                            categories.name = item.reyon_adi.Trim();
                            categories.pageTitle = item.reyon_adi.Trim();
                            categories.slug = item.reyon_adi.Trim().ToLower();
                            categories.showcaseContent = item.reyon_adi.Trim();
                            categories.distributorCode = item.reyon_kod.Trim();
                            categories.sortOrder = indexX;
                            categories.status = 1;
                            ideaOp.SetCategories($"https://camlicasupermarket.myideasoft.com/api/categories", Program.token.access_token, categories);
                            continue;
                        }


                        category.name = item.reyon_adi.Trim();
                        category.pageTitle = item.reyon_adi.Trim();
                        category.slug = item.reyon_adi.Trim().ToLower();
                        category.showcaseContent = item.reyon_adi.Trim();

                        ideaOp.PutCategories($"https://camlicasupermarket.myideasoft.com/api/categories", Program.token.access_token, category);

                        indexX++;


                    }


                }


                var stgrup = stokOp.GetGrup();
                if (stgrup != null)
                {
                    foreach (var item in stgrup)
                    {
                        Console.WriteLine(item.grup_adi + " kontrol ediliyor");


                        var category = (from f in categoryList
                                        where f.distributorCode == item.grup_kod.Trim()
                                        select f).FirstOrDefault();

                        if (category == null)
                        {
                            Categories categories = new Categories();
                            categories.name = item.grup_adi.Trim();
                            categories.pageTitle = item.grup_adi.Trim();
                            categories.slug = item.grup_adi.Trim().ToLower();
                            categories.showcaseContent = item.grup_adi.Trim();
                            categories.distributorCode = item.grup_kod.Trim();
                            categories.sortOrder = indexX;
                            categories.status = 1;

                            var catg = (from f in categoryList
                                        where f.distributorCode == item.grup_reyon_kod.Trim()
                                        select f).FirstOrDefault();

                            if (catg == null)
                                continue;

                            categories.parent = catg;

                            ideaOp.SetCategories($"https://camlicasupermarket.myideasoft.com/api/categories", Program.token.access_token, categories);
                            continue;
                        }


                        category.name = item.grup_adi.Trim();
                        category.pageTitle = item.grup_adi.Trim();
                        category.slug = item.grup_adi.Trim().ToLower();
                        category.showcaseContent = item.grup_adi.Trim();

                        ideaOp.PutCategories($"https://camlicasupermarket.myideasoft.com/api/categories", Program.token.access_token, category);

                        indexX++;
                    }
                }


                Console.WriteLine("Idea Stoklar çekiliyor");
                var stoklist = stokOp.getStokListV3();
                if (stoklist == null)
                    return;

                //stoklist = stoklist.Where(w => w.stok_kod.Trim() == "012395").ToList();

                int index = 1;

                foreach (var item in stoklist)
                {
                    index++;
                    try
                    {
                        var prod = ideaOp.GetStockList(item.stok_kod.Trim());
                        if (prod == null || prod.Count <= 0)
                        {
                            Products Pproduct = new Products();

                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.barcode = item.stok_barkod1;
                            //product.brandSortOrder = "";


                            //product.campaignedSortOrder = "";
                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.customShippingCost = 0;
                            //product.customShippingDisabled = 0;
                            //product.discount = 0;
                            //product.discountedSortOrder = 0;

                            Pproduct.distributor = "";

                            //product.featuredSortOrder = "";
                            Pproduct.fullName = item.stok_cinsi1.Trim();
                            Pproduct.gift = "";
                            Pproduct.hasOption = 0;
                            //Pproduct.homeSortOrder = items.homeSortOrder;
                            Pproduct.installmentThreshold = "";
                            Pproduct.isGifted = 0;
                            Pproduct.marketPriceDetail = 0;
                            Pproduct.metaDescription = item.stok_not;
                            Pproduct.metaKeywords = item.stok_not;
                            Pproduct.moneyOrderDiscount = 0;
                            Pproduct.name = item.stok_cinsi1.Trim();
                            //product.newSortOrder = "";
                            Pproduct.pageTitle = item.stok_cinsi1.Trim();
                            Pproduct.parent = null;


                            //product.popularSortOrder = "";

                            if (item.stok_fiyati2 != 0)
                            {
                                Pproduct.discount = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati2);
                                Pproduct.discountType = 0;
                            }
                            else
                            {
                                Pproduct.discount = 0;
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.discountType = 1;
                            }


                            Pproduct.searchKeywords = item.stok_cinsi1.ToString();
                            //Pproduct.stockTypeLabel = "Piece";
                            if (item.stok_birim1.Trim().Equals("ADET"))
                            {
                                Pproduct.stockTypeLabel = "Piece";
                            }
                            else if (item.stok_birim1.Trim().Equals("KG"))
                            {
                                Pproduct.stockTypeLabel = "kg";
                            }
                            Pproduct.volumetricWeight = 0;
                            //product.stockAmount = Convert.ToInt32(stoks.stok_bakiye);
                            //Pproduct.stockAmount = 999;
                            if (!string.IsNullOrEmpty(item.stok_ozelkod1))
                            {
                                if (item.stok_ozelkod1.Trim() == "S")

                                {
                                    Pproduct.stockAmount = 999;
                                    Pproduct.status = 1;
                                }
                                else
                                {
                                    Pproduct.stockAmount = 0;
                                    Pproduct.status = 0;

                                }
                            }
                            else
                            {
                                Pproduct.stockAmount = 0;
                                Pproduct.status = 0;

                            }


                            Pproduct.warranty = 24;
                            Pproduct.sku = item.stok_kod.ToString();

                            var response = ideaOp.PostStockListV2(Pproduct);
                            var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);

                            continue;
                        }


                        foreach (var items in prod)
                        {
                            Products Pproduct = new Products();

                            Pproduct.id = items.id;

                            if (items.brand != null)
                            {
                                Pproduct.brand = new ProductBrand();
                                Pproduct.brand.id = items.brand.id;
                            }

                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.barcode = item.stok_barkod1;
                            //product.brandSortOrder = "";


                            //product.campaignedSortOrder = "";
                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.customShippingCost = 0;
                            //product.customShippingDisabled = 0;
                            //product.discount = 0;
                            //product.discountedSortOrder = 0;

                            Pproduct.distributor = "";

                            //product.featuredSortOrder = "";
                            Pproduct.fullName = item.stok_cinsi1.Trim();
                            Pproduct.gift = "";
                            Pproduct.hasOption = 0;
                            Pproduct.homeSortOrder = items.homeSortOrder;
                            Pproduct.installmentThreshold = "";
                            Pproduct.isGifted = 0;
                            Pproduct.marketPriceDetail = 0;
                            Pproduct.metaDescription = item.stok_not;
                            Pproduct.metaKeywords = item.stok_not;
                            Pproduct.moneyOrderDiscount = 0;
                            Pproduct.name = item.stok_cinsi1.Trim();
                            //product.newSortOrder = "";
                            Pproduct.pageTitle = item.stok_cinsi1.Trim();
                            Pproduct.parent = null;

                            //product.popularSortOrder = "";

                            if (item.stok_fiyati2 != 0)
                            {
                                Pproduct.discount = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati2);
                                Pproduct.discountType = 0;
                            }
                            else
                            {
                                Pproduct.discount = 0;
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.discountType = 1;
                            }


                            Pproduct.searchKeywords = item.stok_cinsi1.ToString();
                            //Pproduct.stockTypeLabel = "Piece";
                            if (item.stok_birim1.Trim().Equals("ADET"))
                            {
                                Pproduct.stockTypeLabel = "Piece";
                            }
                            else if (item.stok_birim1.Trim().Equals("KG"))
                            {
                                Pproduct.stockTypeLabel = "kg";
                            }
                            Pproduct.volumetricWeight = 0;
                            //product.stockAmount = Convert.ToInt32(stoks.stok_bakiye);
                            if (!string.IsNullOrEmpty(item.stok_ozelkod1))
                            {
                                if (item.stok_ozelkod1.Trim() == "S")

                                {
                                    Pproduct.stockAmount = 999;
                                    Pproduct.status = 1;
                                }
                                else
                                {
                                    Pproduct.stockAmount = 0;
                                    Pproduct.status = 0;

                                }
                            }
                            else
                            {
                                Pproduct.stockAmount = 0;
                                Pproduct.status = 0;

                            }


                            Pproduct.warranty = 24;
                            Pproduct.sku = item.stok_kod.ToString();


                            var response = ideaOp.PutStockListV2(Pproduct);
                            //var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);





                            string kategoriAdi = "";
                            if (!string.IsNullOrEmpty(item.stok_grupkod.Trim()))
                                kategoriAdi = item.stok_grupkod.Trim();
                            else
                                kategoriAdi = item.stok_reyonkod.Trim();


                            var category = (from f in categoryList
                                            where f.distributorCode == kategoriAdi
                                            select f).FirstOrDefault();

                            if (category == null)
                                continue;


                            if (items.productToCategories.Count >= 1)
                                foreach (var itemCat in items.productToCategories)
                                {
                                    if (category.id != itemCat.category.id)
                                    {

                                        foreach (var cat in items.productToCategories)
                                        {
                                            if (cat.category.id == 470)
                                                continue;

                                            ideaOp.DeleteProductCategory(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/product_to_categories/{cat.id}");
                                        }

                                        ProductCategory productCategory = new ProductCategory();
                                        productCategory.category = new Categoriess();
                                        productCategory.product = new Product();
                                        productCategory.category.id = category.id;
                                        productCategory.product.id = items.id;



                                        ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com/api/product_to_categories", productCategory);

                                    }
                                }
                            else
                            {
                                ProductCategory productCategory = new ProductCategory();
                                productCategory.category = new Categoriess();
                                productCategory.product = new Product();
                                productCategory.category.id = category.id;
                                productCategory.product.id = items.id;

                                ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com/api/product_to_categories", productCategory);
                            }
                        }

                        Console.WriteLine(stoklist.Count + "----> " + index + " " + item.stok_kod.Trim() + " tamamlandı.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(stoklist.Count + "----> " + index + " " + item.stok_kod.Trim() + ex.Message);
                    }


                }


                var stoklist4 = stokOp.getStokListV5();
                if (stoklist4 == null)
                    return;



                foreach (var item in stoklist4)
                {
                    index++;
                    try
                    {
                        var prod = ideaOp.GetStockList(item.stok_kod.Trim());
                        if (prod == null || prod.Count <= 0)
                        {

                            continue;
                        }

                        foreach (var items in prod)
                        {
                            Products Pproduct = new Products();

                            Pproduct.id = items.id;

                            if (items.brand != null)
                            {
                                Pproduct.brand = new ProductBrand();
                                Pproduct.brand.id = items.brand.id;
                            }

                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.barcode = item.stok_barkod1;
                            //product.brandSortOrder = "";


                            //product.campaignedSortOrder = "";
                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.customShippingCost = 0;
                            //product.customShippingDisabled = 0;
                            //product.discount = 0;
                            //product.discountedSortOrder = 0;

                            Pproduct.distributor = "";

                            //product.featuredSortOrder = "";
                            Pproduct.fullName = item.stok_cinsi1.Trim();
                            Pproduct.gift = "";
                            Pproduct.hasOption = 0;
                            Pproduct.homeSortOrder = items.homeSortOrder;
                            Pproduct.installmentThreshold = "";
                            Pproduct.isGifted = 0;
                            Pproduct.marketPriceDetail = 0;
                            Pproduct.metaDescription = item.stok_not;
                            Pproduct.metaKeywords = item.stok_not;
                            Pproduct.moneyOrderDiscount = 0;
                            Pproduct.name = item.stok_cinsi1.Trim();
                            //product.newSortOrder = "";
                            Pproduct.pageTitle = item.stok_cinsi1.Trim();
                            Pproduct.parent = null;

                            //product.popularSortOrder = "";

                            if (item.stok_fiyati2 != 0)
                            {
                                Pproduct.discount = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati2);
                                Pproduct.discountType = 0;
                            }
                            else
                            {
                                Pproduct.discount = 0;
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.discountType = 1;
                            }


                            Pproduct.searchKeywords = item.stok_cinsi1.ToString();
                            //Pproduct.stockTypeLabel = "Piece";
                            if (item.stok_birim1.Trim().Equals("ADET"))
                            {
                                Pproduct.stockTypeLabel = "Piece";
                            }
                            else if (item.stok_birim1.Trim().Equals("KG"))
                            {
                                Pproduct.stockTypeLabel = "kg";
                            }
                            Pproduct.volumetricWeight = 0;
                            //product.stockAmount = Convert.ToInt32(stoks.stok_bakiye);
                            Pproduct.stockAmount = 0;
                            Pproduct.status = 0;

                            Pproduct.warranty = 24;
                            Pproduct.sku = item.stok_kod.ToString();


                            var response = ideaOp.PutStockListV2(Pproduct);
                            //var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);





                            string kategoriAdi = "";
                            if (!string.IsNullOrEmpty(item.stok_grupkod.Trim()))
                                kategoriAdi = item.stok_grupkod.Trim();
                            else
                                kategoriAdi = item.stok_reyonkod.Trim();


                            var category = (from f in categoryList
                                            where f.distributorCode == kategoriAdi
                                            select f).FirstOrDefault();

                            if (category == null)
                                continue;


                            if (items.productToCategories.Count >= 1)
                                foreach (var itemCat in items.productToCategories)
                                {
                                    if (category.id != itemCat.category.id)
                                    {

                                        foreach (var cat in items.productToCategories)
                                        {
                                            if (cat.category.id == 470)
                                                continue;

                                            ideaOp.DeleteProductCategory(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/product_to_categories/{cat.id}");
                                        }

                                        ProductCategory productCategory = new ProductCategory();
                                        productCategory.category = new Categoriess();
                                        productCategory.product = new Product();
                                        productCategory.category.id = category.id;
                                        productCategory.product.id = items.id;



                                        ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com/api/product_to_categories", productCategory);

                                    }
                                }
                            else
                            {
                                ProductCategory productCategory = new ProductCategory();
                                productCategory.category = new Categoriess();
                                productCategory.product = new Product();
                                productCategory.category.id = category.id;
                                productCategory.product.id = items.id;

                                ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com/api/product_to_categories", productCategory);
                            }
                        }

                        Console.WriteLine(stoklist4.Count + "----> " + index + " " + item.stok_kod.Trim() + " tamamlandı.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(stoklist4.Count + "----> " + index + " " + item.stok_kod.Trim() + ex.Message);
                    }


                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }


        private static void UpdateChangeV2(IdeaSoftAutOperations autOp, IdeaSoftStokOperations ideaOp, StokOperations stokOp)
        {
            url = logUrl + "\\" + DateTime.Today.ToString("ddMMyyyy") + "log.txt";
            try
            {
                //string autJson = Environment.CurrentDirectory + "\\aut.json";
                string autJson = "c:\\Entegrasyon\\aut.json";
                if (!File.Exists(autJson))
                {
                    Console.WriteLine("Dosya bulunamadı.");
                    Console.ReadLine();
                    return;
                }

                if (!File.Exists(url))
                {
                    using (StreamWriter sw = File.CreateText(url))
                    {
                        sw.WriteLine("-----------------------------------------------------");
                    }
                }


                string aut = System.IO.File.ReadAllText(autJson);

                token = JsonConvert.DeserializeObject<Token>(aut);

                TokenPost post = new TokenPost();
                post.client_id = AppSettings.clientId;
                post.client_secret = AppSettings.clientSecret;
                post.grant_type = AppSettings.grant_type;
                post.refresh_token = token.refresh_token;

                if (token.son_kullanim_tarih < DateTime.Now)
                {
                    if (string.IsNullOrEmpty(post.refresh_token))
                    {
                        Console.WriteLine("Token ulaşılamadı.....");
                        Console.ReadKey();
                        return;
                    }

                    token = autOp.GetToken(post);
                    if (token != null)
                    {
                        token.tarih = DateTime.Now;
                        token.son_kullanim_tarih = token.tarih.AddHours(23);
                    }
                    string autToken = JsonConvert.SerializeObject(token);

                    File.WriteAllText(autJson, autToken);
                }

                var stoklist = stokOp.getStokListV4();
                if (stoklist == null)
                    return;

                int index = 1;

                foreach (var item in stoklist)
                {
                    try
                    {
                        var prod = ideaOp.GetStockList(item.stok_kod.Trim());
                        if (prod == null || prod.Count <= 0)
                        {
                            continue;
                        }


                        foreach (var items in prod)
                        {
                            Products Pproduct = new Products();

                            Pproduct.id = items.id;

                            if (items.brand != null)
                            {
                                Pproduct.brand = new ProductBrand();
                                Pproduct.brand.id = items.brand.id;
                            }

                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.barcode = item.stok_barkod1;
                            //product.brandSortOrder = "";


                            //product.campaignedSortOrder = "";
                            Pproduct.currency = new ProductCurrency();
                            Pproduct.currency.id = 3;
                            Pproduct.customShippingCost = 0;
                            //product.customShippingDisabled = 0;
                            //product.discount = 0;
                            //product.discountedSortOrder = 0;

                            Pproduct.distributor = "";

                            //product.featuredSortOrder = "";
                            Pproduct.fullName = item.stok_cinsi1.Trim();
                            Pproduct.gift = "";
                            Pproduct.hasOption = 0;
                            Pproduct.homeSortOrder = items.homeSortOrder;
                            Pproduct.installmentThreshold = "";
                            Pproduct.isGifted = 0;
                            Pproduct.marketPriceDetail = 0;
                            Pproduct.metaDescription = item.stok_not;
                            Pproduct.metaKeywords = item.stok_not;
                            Pproduct.moneyOrderDiscount = 0;
                            Pproduct.name = item.stok_cinsi1.Trim();
                            //product.newSortOrder = "";
                            Pproduct.pageTitle = item.stok_cinsi1.Trim();
                            Pproduct.parent = null;
                            Pproduct.status = 1;

                            //product.popularSortOrder = "";

                            if (item.stok_fiyati2 != 0)
                            {
                                Pproduct.discount = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati2);
                                Pproduct.discountType = 0;
                            }
                            else
                            {
                                Pproduct.discount = 0;
                                Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.price1 = Convert.ToDouble(item.stok_fiyati1);
                                Pproduct.discountType = 1;
                            }


                            Pproduct.searchKeywords = item.stok_cinsi1.ToString();
                            //Pproduct.stockTypeLabel = "Piece";
                            if (item.stok_birim1.Trim().Equals("ADET"))
                            {
                                Pproduct.stockTypeLabel = "Piece";
                            }
                            else if (item.stok_birim1.Trim().Equals("KG"))
                            {
                                Pproduct.stockTypeLabel = "kg";
                            }
                            Pproduct.volumetricWeight = 0;
                            //product.stockAmount = Convert.ToInt32(stoks.stok_bakiye);
                            Pproduct.stockAmount = 999;
                            Pproduct.warranty = 24;
                            Pproduct.sku = item.stok_kod.ToString();
                            Pproduct.status = 0;

                            var response = ideaOp.PutStockListV2(Pproduct);
                            //var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);

                        }

                        Console.WriteLine(stoklist.Count + "----> " + index + " " + item.stok_kod.Trim() + " tamamlandı.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(stoklist.Count + "----> " + index + " " + item.stok_kod.Trim() + ex.Message);
                    }

                    index++;
                }



                //int index = 0;
                //while (true)
                //{
                //    var stoklist = stokOp.getStokListV2(index.ToString(), "10");
                //    if (stoklist == null || stoklist.Count <= 0)
                //        break;

                //    foreach (var item in stoklist)
                //    {
                //        try
                //        {
                //            var prod = ideaOp.GetStockList(item.stok_kod.Trim());
                //            if (prod == null || prod.Count <= 0)
                //            {
                //                Products Pproduct = new Products();

                //                Pproduct.currency = new ProductCurrency();
                //                Pproduct.currency.id = 3;
                //                Pproduct.barcode = item.stok_barkod1;
                //                //product.brandSortOrder = "";


                //                //product.campaignedSortOrder = "";
                //                Pproduct.currency = new ProductCurrency();
                //                Pproduct.currency.id = 3;
                //                Pproduct.customShippingCost = 0;
                //                //product.customShippingDisabled = 0;
                //                //product.discount = 0;
                //                //product.discountedSortOrder = 0;

                //                Pproduct.distributor = "";

                //                //product.featuredSortOrder = "";
                //                Pproduct.fullName = item.stok_cinsi1.Trim();
                //                Pproduct.gift = "";
                //                Pproduct.hasOption = 0;
                //                //Pproduct.homeSortOrder = items.homeSortOrder;
                //                Pproduct.installmentThreshold = "";
                //                Pproduct.isGifted = 0;
                //                Pproduct.marketPriceDetail = 0;
                //                Pproduct.metaDescription = item.stok_not;
                //                Pproduct.metaKeywords = item.stok_not;
                //                Pproduct.moneyOrderDiscount = 0;
                //                Pproduct.name = item.stok_cinsi1.Trim();
                //                //product.newSortOrder = "";
                //                Pproduct.pageTitle = item.stok_cinsi1.Trim();
                //                Pproduct.parent = null;
                //                Pproduct.status = 1;

                //                //product.popularSortOrder = "";

                //                if (item.stok_fiyati2 != 0)
                //                {
                //                    Pproduct.discount = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.price1 = Convert.ToDouble(item.stok_fiyati2);
                //                    Pproduct.discountType = 0;
                //                }
                //                else
                //                {
                //                    Pproduct.discount = 0;
                //                    Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.price1 = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.discountType = 1;
                //                }


                //                Pproduct.searchKeywords = item.stok_cinsi1.ToString();
                //                //Pproduct.stockTypeLabel = "Piece";
                //                if (item.stok_birim1.Trim().Equals("ADET"))
                //                {
                //                    Pproduct.stockTypeLabel = "Piece";
                //                }
                //                else if (item.stok_birim1.Trim().Equals("KG"))
                //                {
                //                    Pproduct.stockTypeLabel = "kg";
                //                }
                //                Pproduct.volumetricWeight = 0;
                //                //product.stockAmount = Convert.ToInt32(stoks.stok_bakiye);
                //                Pproduct.stockAmount = 999;
                //                Pproduct.warranty = 24;
                //                Pproduct.sku = item.stok_kod.ToString();

                //                var response = ideaOp.PostStockListV2(Pproduct);
                //                var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);

                //                continue;
                //            }


                //            foreach (var items in prod)
                //            {
                //                Products Pproduct = new Products();

                //                Pproduct.id = items.id;

                //                if (items.brand != null)
                //                {
                //                    Pproduct.brand = new ProductBrand();
                //                    Pproduct.brand.id = items.brand.id;
                //                }

                //                Pproduct.currency = new ProductCurrency();
                //                Pproduct.currency.id = 3;
                //                Pproduct.barcode = item.stok_barkod1;
                //                //product.brandSortOrder = "";


                //                //product.campaignedSortOrder = "";
                //                Pproduct.currency = new ProductCurrency();
                //                Pproduct.currency.id = 3;
                //                Pproduct.customShippingCost = 0;
                //                //product.customShippingDisabled = 0;
                //                //product.discount = 0;
                //                //product.discountedSortOrder = 0;

                //                Pproduct.distributor = "";

                //                //product.featuredSortOrder = "";
                //                Pproduct.fullName = item.stok_cinsi1.Trim();
                //                Pproduct.gift = "";
                //                Pproduct.hasOption = 0;
                //                Pproduct.homeSortOrder = items.homeSortOrder;
                //                Pproduct.installmentThreshold = "";
                //                Pproduct.isGifted = 0;
                //                Pproduct.marketPriceDetail = 0;
                //                Pproduct.metaDescription = item.stok_not;
                //                Pproduct.metaKeywords = item.stok_not;
                //                Pproduct.moneyOrderDiscount = 0;
                //                Pproduct.name = item.stok_cinsi1.Trim();
                //                //product.newSortOrder = "";
                //                Pproduct.pageTitle = item.stok_cinsi1.Trim();
                //                Pproduct.parent = null;
                //                Pproduct.status = 1;

                //                //product.popularSortOrder = "";

                //                if (item.stok_fiyati2 != 0)
                //                {
                //                    Pproduct.discount = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.price1 = Convert.ToDouble(item.stok_fiyati2);
                //                    Pproduct.discountType = 0;
                //                }
                //                else
                //                {
                //                    Pproduct.discount = 0;
                //                    Pproduct.buyingPrice = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.price1 = Convert.ToDouble(item.stok_fiyati1);
                //                    Pproduct.discountType = 1;
                //                }


                //                Pproduct.searchKeywords = item.stok_cinsi1.ToString();
                //                //Pproduct.stockTypeLabel = "Piece";
                //                if (item.stok_birim1.Trim().Equals("ADET"))
                //                {
                //                    Pproduct.stockTypeLabel = "Piece";
                //                }
                //                else if (item.stok_birim1.Trim().Equals("KG"))
                //                {
                //                    Pproduct.stockTypeLabel = "kg";
                //                }
                //                Pproduct.volumetricWeight = 0;
                //                //product.stockAmount = Convert.ToInt32(stoks.stok_bakiye);
                //                Pproduct.stockAmount = 999;
                //                Pproduct.warranty = 24;
                //                Pproduct.sku = item.stok_kod.ToString();


                //                var response = ideaOp.PutStockListV2(Pproduct);
                //                //var productss = JsonConvert.DeserializeObject<ResponseProduct>(response);





                //                string kategoriAdi = "";
                //                if (!string.IsNullOrEmpty(item.stok_grupkod.Trim()))
                //                    kategoriAdi = item.stok_grupkod.Trim();
                //                else
                //                    kategoriAdi = item.stok_reyonkod.Trim();


                //                var category = (from f in categoryList
                //                                where f.distributorCode == kategoriAdi
                //                                select f).FirstOrDefault();

                //                if (category == null)
                //                    continue;


                //                if (items.productToCategories.Count >= 1)
                //                    foreach (var itemCat in items.productToCategories)
                //                    {
                //                        if (category.id != itemCat.category.id)
                //                        {

                //                            foreach (var cat in items.productToCategories)
                //                            {
                //                                if (cat.category.id == 470)
                //                                    continue;

                //                                ideaOp.DeleteProductCategory(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/product_to_categories/{cat.id}");
                //                            }

                //                            ProductCategory productCategory = new ProductCategory();
                //                            productCategory.category = new Categoriess();
                //                            productCategory.product = new Product();
                //                            productCategory.category.id = category.id;
                //                            productCategory.product.id = items.id;



                //                            ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com/api/product_to_categories", productCategory);

                //                        }
                //                    }
                //                else
                //                {
                //                    ProductCategory productCategory = new ProductCategory();
                //                    productCategory.category = new Categoriess();
                //                    productCategory.product = new Product();
                //                    productCategory.category.id = category.id;
                //                    productCategory.product.id = items.id;

                //                    ideaOp.PutProductCategory(Program.token.access_token, "https://camlicasupermarket.myideasoft.com/api/product_to_categories", productCategory);
                //                }
                //            }

                //            Console.WriteLine(item.stok_kod + " tamamlandı.");
                //        }
                //        catch (Exception ex)
                //        {
                //            Console.WriteLine(item.stok_kod + ex.Message);
                //        }
                //    }

                //    index += 10;
                //}
                //ideaOp.GetStockList()
                //if (ideaOp.stockList == null)
                //{
                //    writeLog(" Sonuç... " + " Hata ürün listesi çekilemedi" + DateTime.Now);
                //    return;
                //}




            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private static void GetStockCart(IdeaSoftAutOperations autOp, IdeaSoftStokOperations ideaOp, StokOperations stokOp)
        {
            url = logUrl + "\\" + DateTime.Today.ToString("ddMMyyyy") + "log.txt";

            try
            {
                //string autJson = Environment.CurrentDirectory + "\\aut.json";
                string autJson = "c:\\Entegrasyon\\aut.json";
                if (!File.Exists(autJson))
                {
                    Console.WriteLine("Dosya bulunamadı.");
                    Console.ReadLine();
                    return;
                }

                if (!File.Exists(url))
                {
                    using (StreamWriter sw = File.CreateText(url))
                    {
                        sw.WriteLine("-----------------------------------------------------");
                    }
                }


                string aut = System.IO.File.ReadAllText(autJson);

                token = JsonConvert.DeserializeObject<Token>(aut);

                TokenPost post = new TokenPost();
                post.client_id = AppSettings.clientId;
                post.client_secret = AppSettings.clientSecret;
                post.grant_type = AppSettings.grant_type;
                post.refresh_token = token.refresh_token;

                token = autOp.GetToken(post);
                string autToken = JsonConvert.SerializeObject(token);

                File.WriteAllText(autJson, autToken);

                ideaOp.GetStockList();
                if (ideaOp.stockList == null)
                {
                    writeLog(" Sonuç... " + " Hata ürün listesi çekilemedi" + DateTime.Now);
                    return;
                }
                int count = ideaOp.stockList.Count;
                foreach (var item in ideaOp.stockList)
                {
                    Thread.Sleep(1000);
                    var stoks = stokOp.getStokList(item.sku);

                    if (stoks == null)
                    {

                        Console.WriteLine(item.sku + " kodlu ürün bulunamadı....");
                        continue;

                    }

                    if (item.images.Count == 0)
                        continue;

                    string id = item.images.FirstOrDefault().directoryName.ToString();
                    string fileName = item.images.FirstOrDefault().filename + "." + item.images.FirstOrDefault().extension;
                    string revision = item.images.FirstOrDefault().revision;

                    string imageUrl = $"http://st1.myideasoft.com/idea/gw/86/myassets/products/{id}/{fileName}?revision={revision}";


                    DownloadInvoice(imageUrl, DownloadInvoicePath + stoks.stok_barkod1.Trim() + "." + item.images.FirstOrDefault().extension);







                }



            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                Console.ReadLine();

            }
        }

        private static void GetStockCartSend(IdeaSoftAutOperations autOp, IdeaSoftStokOperations ideaOp, StokOperations stokOp)
        {
            url = logUrl + "\\" + DateTime.Today.ToString("ddMMyyyy") + "log.txt";

            try
            {
                string autJson = Environment.CurrentDirectory + "\\aut.json";
                //string autJson = "c:\\Entegrasyon\\aut.json";
                if (!File.Exists(autJson))
                {
                    Console.WriteLine("Dosya bulunamadı.");
                    Console.ReadLine();
                    return;
                }

                if (!File.Exists(url))
                {
                    using (StreamWriter sw = File.CreateText(url))
                    {
                        sw.WriteLine("-----------------------------------------------------");
                    }
                }
                SiteOperations siteOp = new SiteOperations();

                //string aut = System.IO.File.ReadAllText(autJson);

                //token = JsonConvert.DeserializeObject<Token>(aut);

                //TokenPost post = new TokenPost();
                //post.client_id = AppSettings.clientId;
                //post.client_secret = AppSettings.clientSecret;
                //post.grant_type = AppSettings.grant_type;
                //post.refresh_token = token.refresh_token;

                //token = autOp.GetToken(post);
                //string autToken = JsonConvert.SerializeObject(token);

                //File.WriteAllText(autJson, autToken);

                //ideaOp.GetStockList();
                //if (ideaOp.stockList == null)
                //{
                //    writeLog(" Sonuç... " + " Hata ürün listesi çekilemedi" + DateTime.Now);
                //    return;
                //}
                //int count = ideaOp.stockList.Count;
                //foreach (var item in ideaOp.stockList)
                //{
                //    //Thread.Sleep(1000);
                //    var stoks = stokOp.getStokList(item.sku);

                //    if (stoks == null)
                //    {

                //        Console.WriteLine(item.sku + " kodlu ürün bulunamadı....");
                //        continue;

                //    }

                //}





                List<STREYON> _reyon = stokOp.GetReyon();

                foreach (var item in _reyon)
                {

                    anakategori kategori = new anakategori();
                    kategori.ad = item.reyon_adi.Trim();
                    kategori.isActive = true;
                    siteOp.anaKategoriInsert(kategori);
                }

                List<STGRUP> _grup = stokOp.GetGrup();
                List<anakategori> anakategoris = siteOp.getAnakategoriList();

                foreach (var item in _grup)
                {
                    KATEGORI _kategoris = new KATEGORI();
                    _kategoris.adi = item.grup_adi.Trim();
                    _kategoris.images = "";
                    _kategoris.isActive = true;

                    var reyons = stokOp.GetReyon(item.grup_reyon_kod);
                    if (reyons == null)
                        continue;




                    int _anaKategoriId = anakategoris.Where(w => w.ad == reyons.reyon_adi.Trim()).Select(s => s.id).FirstOrDefault();

                    if (_anaKategoriId == 0)
                    {
                        continue;
                    }


                    _kategoris.anakategoriID_id = _anaKategoriId;

                    siteOp.kategoriInsert(_kategoris);
                }



                var _marka = stokOp.GetMarka();
                foreach (var item in _marka)
                {
                    siteOp.markaInsert(item);
                }



                var _stoks = stokOp.getStokSSListAll();

                var reyon = stokOp.GetReyon();
                var grup = stokOp.GetGrup();


                var _anakategori = siteOp.getAnakategoriList();
                var _kategori = siteOp.getKategoriList();

                foreach (var item in _stoks)
                {
                    URUN _urun = new URUN();
                    _urun.ad = item.stok_cinsi1.Trim();
                    _urun.alis_kdv = Convert.ToInt32(item.stok_alis_kdv);
                    _urun.barkod = item.stok_barkod1.Trim();
                    _urun.birim_fiyat = Convert.ToDouble(item.stok_fiyati1);
                    _urun.isActive = true;
                    _urun.kod = item.stok_kod.Trim();
                    //_urun.magazaID_id = 1;
                    _urun.perakande_fiyat = 0;
                    _urun.satis_kdv = Convert.ToInt32(item.stok_satis_kdv);
                    _urun.tarih = DateTime.Now;
                    _urun.tip = "";
                    _urun.toptan_fiyat = 0;

                    int resultId = siteOp.urunInsert(_urun);

                    URUN_DETAY _detay = new URUN_DETAY();
                    _detay.aciklama = "";
                    _detay.kargo = "MotoKurye";
                    _detay.kargo_suresi = "1";
                    _detay.markaID_id = 1;
                    _detay.ozellikler = "";
                    _detay.ozet_ozellikler = "";
                    _detay.urunID_id = resultId;



                    siteOp.urunDetayInsert(_detay);



                    var anaKategoriModel = _anakategori.Where(w => w.ad == item.stok_reyon.Trim()).FirstOrDefault();
                    if (anaKategoriModel == null)
                        continue;


                    var kategoriModel = _kategori.Where(w => w.adi == item.stok_grup.Trim()).FirstOrDefault();
                    //if (kategoriModel == null)
                    //    continue;


                    KATEGORILIST _katList = new KATEGORILIST();
                    // _katList.altkategoriAD = "";
                    // _katList.altkategoriID_id = 0;
                    _katList.anakategoriAD = anaKategoriModel.ad;
                    _katList.anakategoriID_id = anaKategoriModel.id;
                    _katList.isActive = true;

                    if (kategoriModel != null)
                    {
                        _katList.kategoriAD = kategoriModel.adi;
                        _katList.kategoriID_id = kategoriModel.id;
                    }

                    _katList.urunID_id = resultId;



                    siteOp.kategoriListInsert(_katList);



                    URUN_RESIM _resim = new URUN_RESIM();
                    _resim.image = null;
                    _resim.isActive = true;
                    _resim.url = $"/Content/images/noImage.jfif.jpg";
                    _resim.urunID_id = resultId;


                    siteOp.urunResimInsert(_resim);

                }

                //var urun = siteOp.getUrunList();
                //var _stoks = stokOp.getStokSSList();
                //foreach (var item in _stoks)
                //{
                //    if (File.Exists(@"D:\lenovo\Projelerim\E-Ticaret\E-Ticaret\Content\images\" + item.stok_barkod1.Trim()+".jpg"))
                //    {
                //        if (item.stok_barkod1.StartsWith("270"))
                //            continue;

                //        var urunId = urun.Where(w => w.barkod == item.stok_barkod1.Trim()).FirstOrDefault();
                //        if (urunId == null)
                //            continue;


                //        string query = $"delete from URUN_RESIM where urunID_id={urunId.id}";
                //        MyDatabase.siteDb.Query(query);

                //        URUN_RESIM _resim = new URUN_RESIM();
                //        _resim.image = null;
                //        _resim.isActive = true;
                //        _resim.url = $"/Content/images/{item.stok_barkod1.Trim()}.jpg";
                //        _resim.urunID_id = urunId.id;


                //        siteOp.urunResimInsert(_resim);

                //    }


                //    if (File.Exists(@"D:\lenovo\Projelerim\E-Ticaret\E-Ticaret\Content\images\" + item.stok_barkod1.Trim() + ".jpeg"))
                //    {
                //        if (item.stok_barkod1.StartsWith("270"))
                //            continue;

                //        var urunId = urun.Where(w => w.barkod == item.stok_barkod1.Trim()).FirstOrDefault();
                //        if (urunId == null)
                //            continue;


                //        string query = $"delete from URUN_RESIM where urunID_id={urunId.id}";
                //        MyDatabase.siteDb.Query(query);

                //        URUN_RESIM _resim = new URUN_RESIM();
                //        _resim.image = null;
                //        _resim.isActive = true;
                //        _resim.url = $"/Content/images/noImage.jfif.jpg";
                //        _resim.urunID_id = urunId.id;


                //        siteOp.urunResimInsert(_resim);

                //    }
                //}

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
                Console.ReadLine();

            }
        }

        private static void ImageVarmi()
        {
            string ss = @"D:\Projeler\PetkomToIdeSoftIntegrationService\PetkomToIdeSoftIntegrationService\bin\Debug\images";
            string sss = @"D:\Projeler\ArsMotorsXml\images\images";
            string[] dosyalar = System.IO.Directory.GetFiles(sss);
            foreach (var item in dosyalar)
            {
                string[] filename = item.ToString().Split('\\');
                string imagefilename = ss + @"\" + filename[filename.Length - 1];
                if (!File.Exists(imagefilename))
                {
                    File.Copy(sss + "\\" + filename[filename.Length - 1], ss + "\\" + filename[filename.Length - 1]);
                }
            }
        }


        private static void PetkomImageUpdate()
        {
            string ss = @"D:\Projeler\PetkomToIdeSoftIntegrationService\PetkomToIdeSoftIntegrationService\bin\Debug\images";
            string[] dosyalar = System.IO.Directory.GetFiles(ss);
            foreach (var item in dosyalar)
            {
                string[] filename = item.ToString().Split('\\');
                string[] barkod = filename[filename.Length - 1].Split('.');
                string query = $"update STOK_KARTLARI set stok_ozelkod1='S',stok_resim1_url='https://beritanmarket.com/sec/{filename[filename.Length - 1]}' where stok_barkod1='{barkod[0]}'";

                MyDatabase.secDb.Query(query);
            }
        }

        public static void writeLog(string message)
        {
            //var sw = new StreamWriter(url);
            //sw.WriteLine(message);
            //sw.Close();

            if (!File.Exists(url))
            {
                using (StreamWriter sw = File.CreateText(url))
                {
                    sw.WriteLine("-----------------------------------------------------");
                }
            }

            using (StreamWriter sw = File.AppendText(url))
            {
                sw.WriteLine(message);
                sw.WriteLine("\n ---------------------------------------------------------------------------------------------");
            }


        }


        public static string DownloadInvoice(string url, string newName)
        {

            try
            {
                WebClient wc = new WebClient();
                wc.DownloadFile(new Uri(url), newName);
                return newName;
            }
            catch (WebException)
            {
                // add some kind of error processing

                return "";
            }

        }
    }
}
