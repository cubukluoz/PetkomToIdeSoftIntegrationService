using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class IdeaSoftStokOperations
    {

        ApiOperations apiOp;
        public IdeaSoftStokOperations()
        {
            apiOp = new ApiOperations();
        }


        public List<Example> stockList { get; set; }
        public List<Categories> categoriesList { get; set; }


        public List<Example> GetStockList()
        {
            stockList = new List<Example>();
            try
            {

                int page = 1;
                while (true)
                {
                    Thread.Sleep(1000);
                    string result = apiOp.Get(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/products?page={page}&limit=100");
                    if (string.IsNullOrEmpty(result))
                        return stockList;

                    List<Example> list = JsonConvert.DeserializeObject<List<Example>>(result);
                    page++;
                    if (list.Count == 0)
                        return stockList;

                    stockList.AddRange(list);
                    Console.WriteLine("--------------------");
                    Console.WriteLine(page + " sayfa çekiliyor...");
                }
            }
            catch (Exception ex)
            {

                throw;
            }

        }

        public List<Example> GetStockList(string sku)
        {
            stockList = new List<Example>();
            int page = 1;
            while (true)
            {
                string result = apiOp.Get(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/products?page={page}&sku={sku}");
                if (string.IsNullOrEmpty(result))
                    return stockList;

                List<Example> list = JsonConvert.DeserializeObject<List<Example>>(result);
                page++;
                if (list.Count == 0)
                    return stockList;

                stockList.AddRange(list);
            }

        }

        public string PutStockList(Example stok)
        {
            return apiOp.Put(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/products/{stok.id}", stok);
        }

        public string PutStockListV2(Products stok)
        {
            //Thread.Sleep(1000);
            return apiOp.Put(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/products/{stok.id}", stok);
        }

        public string PostStockListV2(Products stok)
        {
            Thread.Sleep(1000);
            return apiOp.Post(Program.token.access_token, $"https://camlicasupermarket.myideasoft.com/api/products", stok);
        }

        public List<Categories> GetCategories(string url, string aut)
        {
            categoriesList = new List<Categories>();
            int page = 1;
            while (true)
            {
                string response = apiOp.Get(aut, url + $"?page={page}&limit=100");

                if (string.IsNullOrEmpty(response))
                    return categoriesList;

                Thread.Sleep(1000);
                var lists = JsonConvert.DeserializeObject<List<Categories>>(response);
                page++;
                if (lists.Count == 0)
                    return categoriesList;

                categoriesList.AddRange(lists);
            }
        }

        public void PutProductCategory(string access_token, string v, ProductCategory productCategory)
        {
            string response = apiOp.Post(access_token, v, productCategory);
        }

        public void DeleteProductCategory(string access_token, string v)
        {
            string response = apiOp.Delete(access_token, v);
        }

        public void DeleteProduct(string access_token, string v)
        {
            string response = apiOp.Delete(access_token, v);
        }

        public bool SetCategories(string url, string aut, Categories categories)
        {
            Thread.Sleep(1000);
            string response = apiOp.Post(aut, url, categories);
            if (string.IsNullOrEmpty(response))
                return false;

            try
            {
                categories = JsonConvert.DeserializeObject<Categories>(response);
                if (categories != null)
                    return true;
            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }

        public bool PutCategories(string url, string aut, Categories categories)
        {
            Thread.Sleep(1000);
            string response = apiOp.Put(aut, url + $"/{categories.id}", categories);
            if (string.IsNullOrEmpty(response))
                return false;

            try
            {
               var categoriess = JsonConvert.DeserializeObject<Categoriess>(response);
                if (categories != null)
                    return true;
            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }
    }
}
