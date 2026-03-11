using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class StokOperations
    {
        public List<STOK_KARTLARI> stokList { get; set; }

        public STOK_KARTLARI stoks { get; set; }

        public List<STREYON> reyons { get; set; }

        public List<STGRUP> grups { get; set; }

        public List<STOK_KARTLARI> getStokList()
        {


            string query = $@"select
                                
                               *,
                               (select sum(f.fth_giren-f.fth_cikan) from FATURA_HAREKET as f where f.fth_stok_recno=s.stok_recno) as stok_bakiye
 
                              from STOK_KARTLARI as s;";


            stokList = MyDatabase.Db.Query<STOK_KARTLARI>(query).ToList();
            if (stokList != null)
            {

                foreach (var item in stokList)
                {
                    var base64 = Convert.ToBase64String(item.stok_image_data);
                    var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                    item.stok_resim1_url = imgSrc;
                }

            }

            return stokList;
        }

        public List<STOK_KARTLARI> getStokSSList()
        {


            string query = $@"select
                                
                               *
 
                              from STOK_KARTLARI as s;";


            stokList = MyDatabase.Db.Query<STOK_KARTLARI>(query).ToList();
            if (stokList != null)
            {

                //foreach (var item in stokList)
                //{
                //    var base64 = Convert.ToBase64String(item.stok_image_data);
                //    var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                //    item.stok_resim1_url = imgSrc;
                //}

            }

            return stokList;
        }

        public List<STOK_KARTLARI> getStokSSListAll()
        {



            stokList = new List<STOK_KARTLARI>();

            int page = 0;
            while (true)
            {
                var ss = getStokListV2(page.ToString(), "100");
                if (ss.Count <= 0)
                    break;


                stokList.AddRange(ss);

                page += 100;
            }


            return stokList;
        }


        public STOK_KARTLARI getStokList(string sku)
        {


            string query = $@"select
                                
                               *,
                               (select sum(f.fth_giren-f.fth_cikan) from FATURA_HAREKET as f where f.fth_stok_recno=s.stok_recno) as stok_bakiye
 
                              from STOK_KARTLARI as s where s.stok_kod='{sku}';";


            stoks = MyDatabase.Db.Query<STOK_KARTLARI>(query).FirstOrDefault();
            if (stoks != null)
            {
                var base64 = Convert.ToBase64String(stoks.stok_image_data);
                var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                stoks.stok_resim1_url = imgSrc;


            }

            return stoks;
        }


        public List<STOK_KARTLARI> getStokListV2(string limit, string offset)
        {
            List<STOK_KARTLARI> stokLists = new List<STOK_KARTLARI>();
            try
            {
                string query = $@"select
                              s.*,
                             (select top 1 sum(f.fth_giren-f.fth_cikan) from FATURA_HAREKET as f where f.fth_stok_recno=s.stok_recno) as stok_bakiye
                               
                              from STOK_KARTLARI as s  where s.stok_degisim_tarihi>DATEADD(day,-5,stok_degisim_tarihi) and s.stok_ozelkod1='S'
                              order by s.stok_kod 
                              OFFSET {limit} ROWS     
                              FETCH NEXT {offset} ROWS ONLY;";


                stokLists = MyDatabase.Db.Query<STOK_KARTLARI>(query, commandTimeout: 3600).ToList();
                if (stokLists != null)
                {
                    foreach (var item in stokLists)
                    {
                        if (item.stok_image_data == null)
                            continue;

                        var base64 = Convert.ToBase64String(item.stok_image_data);
                        var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                        item.stok_resim1_url = imgSrc;
                    }
                }
            }
            catch (Exception ex)
            {
                stokLists = new List<STOK_KARTLARI>();
                Console.WriteLine($"----------------- Hata stok listesi çekilemedi {ex.Message} limit={limit} & offset={offset} ");
                Console.ReadKey();
            }

            return stokLists;
        }


        public List<STOK_KARTLARI> getStokListV3()
        {
            List<STOK_KARTLARI> stokLists = new List<STOK_KARTLARI>();
            try
            {
                string query = $@"select
                              s.*,
                             (select top 1 sum(f.fth_giren-f.fth_cikan) from FATURA_HAREKET as f where f.fth_stok_recno=s.stok_recno) as stok_bakiye
                               
                              from STOK_KARTLARI as s  where s.stok_degisim_tarihi>DATEADD(day,-5,getdate()) and s.stok_ozelkod1='S';";


                stokLists = MyDatabase.Db.Query<STOK_KARTLARI>(query, commandTimeout: 3600).ToList();
                //if (stokLists != null)
                //{
                //    foreach (var item in stokLists)
                //    {
                //        if (item.stok_image_data == null)
                //            continue;

                //        var base64 = Convert.ToBase64String(item.stok_image_data);
                //        var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                //        item.stok_resim1_url = imgSrc;
                //    }
                //}
            }
            catch (Exception ex)
            {
                stokLists = new List<STOK_KARTLARI>();
                Console.WriteLine($"----------------- Hata stok listesi çekilemedi {ex.Message}");
                Console.ReadKey();
            }

            return stokLists;
        }

        public List<STOK_KARTLARI> getStokListV5()
        {
            List<STOK_KARTLARI> stokLists = new List<STOK_KARTLARI>();
            try
            {
                string query = $@"select
                              s.*,
                             (select top 1 sum(f.fth_giren-f.fth_cikan) from FATURA_HAREKET as f where f.fth_stok_recno=s.stok_recno) as stok_bakiye
                               
                              from STOK_KARTLARI as s  where s.stok_degisim_tarihi>DATEADD(day,-5,getdate()) and s.stok_ozelkod1!='S';";


                stokLists = MyDatabase.Db.Query<STOK_KARTLARI>(query, commandTimeout: 3600).ToList();
                //if (stokLists != null)
                //{
                //    foreach (var item in stokLists)
                //    {
                //        if (item.stok_image_data == null)
                //            continue;

                //        var base64 = Convert.ToBase64String(item.stok_image_data);
                //        var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                //        item.stok_resim1_url = imgSrc;
                //    }
                //}
            }
            catch (Exception ex)
            {
                stokLists = new List<STOK_KARTLARI>();
                Console.WriteLine($"----------------- Hata stok listesi çekilemedi {ex.Message}");
                Console.ReadKey();
            }

            return stokLists;
        }

        public List<STOK_KARTLARI> getStokListV4()
        {
            List<STOK_KARTLARI> stokLists = new List<STOK_KARTLARI>();
            try
            {
                string query = $@"select
                              s.*,
                             (select top 1 sum(f.fth_giren-f.fth_cikan) from FATURA_HAREKET as f where f.fth_stok_recno=s.stok_recno) as stok_bakiye
                               
                              from STOK_KARTLARI as s  where s.stok_degisim_tarihi>DATEADD(day,-5,getdate()) and s.stok_ozelkod1!='S';";


                stokLists = MyDatabase.Db.Query<STOK_KARTLARI>(query, commandTimeout: 3600).ToList();
                //if (stokLists != null)
                //{
                //    foreach (var item in stokLists)
                //    {
                //        if (item.stok_image_data == null)
                //            continue;

                //        var base64 = Convert.ToBase64String(item.stok_image_data);
                //        var imgSrc = String.Format("data:image/jpeg;base64,{0}", base64);
                //        item.stok_resim1_url = imgSrc;
                //    }
                //}
            }
            catch (Exception ex)
            {
                stokLists = new List<STOK_KARTLARI>();
                Console.WriteLine($"----------------- Hata stok listesi çekilemedi {ex.Message}");
                Console.ReadKey();
            }

            return stokLists;
        }

        public List<STREYON> GetReyon()
        {
            reyons = MyDatabase.Db.Query<STREYON>("select * from STREYON").ToList();

            return reyons;
        }

        public STREYON GetReyon(string reyonKod)
        {
            var rreyons = MyDatabase.Db.Query<STREYON>($"select * from STREYON where RTRIM(LTRIM(reyon_kod))='{reyonKod}'").FirstOrDefault();

            return rreyons;
        }

        public List<STGRUP> GetGrup()
        {
            grups = MyDatabase.Db.Query<STGRUP>("select * from STGRUP").ToList();
            return grups;
        }

        public List<MARKA> GetMarka()
        {
            return MyDatabase.Db.Query<dynamic>(@"select s.stok_marka2 from STOK_KARTLARI as s 
                                                  group by s.stok_marka2
                                                  having s.stok_marka2!=''").Select(s => new MARKA()
            {

                ad = s.stok_marka2,
                id = 0,
                isActive = true


            }).ToList();
        }


    }
}
