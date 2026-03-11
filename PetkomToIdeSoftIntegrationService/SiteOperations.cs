using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetkomToIdeSoftIntegrationService
{
    public class SiteOperations
    {




        public bool anaKategoriInsert(anakategori _anaKategori)
        {
            try
            {

                int count = MyDatabase.siteDb.Query<int>($"select count(0) from ANAKATEGORI where ad='{_anaKategori.ad.Trim()}'").FirstOrDefault();
                if (count > 0)
                    return true;

                string query = @"INSERT INTO [dbo].[ANAKATEGORI]
                                       ([ad]
                                       ,[isActive])
                                 VALUES
                                       (@ad
                                       ,@isActive)";


                MyDatabase.siteDb.Query(query, _anaKategori);
                return true;



            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public int getAnakategoriByName(string kategoriName)
        {
            return MyDatabase.siteDb.Query<int>($"select id from ANAKATEGORI where ad='{kategoriName.Trim()}'").FirstOrDefault();
        }

        public List<anakategori> getAnakategoriList()
        {
            return MyDatabase.siteDb.Query<anakategori>($"select * from ANAKATEGORI").ToList();
        }

        public List<KATEGORI> getKategoriList()
        {
            return MyDatabase.siteDb.Query<KATEGORI>($"select * from KATEGORI").ToList();
        }

        public bool kategoriInsert(KATEGORI _kategori)
        {
            try
            {

                int count = MyDatabase.siteDb.Query<int>($"select count(0) from KATEGORI where adi='{_kategori.adi.Trim()}'").FirstOrDefault();
                if (count > 0)
                    return true;

                string query = @"INSERT INTO [dbo].[KATEGORI]
                                         ([adi]
                                         ,[images]
                                         ,[isActive]
                                         ,[anakategoriID_id])
                                   VALUES
                                         (@adi
                                         ,@images
                                         ,@isActive
                                         ,@anakategoriID_id)";


                MyDatabase.siteDb.Query(query, _kategori);
                return true;



            }
            catch (Exception ex)
            {

                return false;
            }
        }


        public bool markaInsert(MARKA _marka)
        {
            MyDatabase.siteDb.Query(@"INSERT INTO [dbo].[MARKA]
                                             ([ad]
                                             ,[isActive])
                                       VALUES
                                             (@ad
                                             ,@isActive)", _marka);
            return true;
        }


        public int urunInsert(URUN _urun)
        {
            string query = @"INSERT INTO [dbo].[URUN]
                                   ([tip]
                                   ,[barkod]
                                   ,[kod]
                                   ,[ad]
                                   ,[toptan_fiyat]
                                   ,[perakande_fiyat]
                                   ,[birim_fiyat]
                                   ,[alis_kdv]
                                   ,[satis_kdv]
                                   ,[isActive]
                                   ,[tarih]
                                   ,[magazaID_id])
                            output inserted.id
                             VALUES
                                   (@tip
                                   ,@barkod
                                   ,@kod
                                   ,@ad
                                   ,@toptan_fiyat
                                   ,@perakande_fiyat
                                   ,@birim_fiyat
                                   ,@alis_kdv
                                   ,@satis_kdv
                                   ,@isActive
                                   ,@tarih
                                   ,@magazaID_id)";

            return MyDatabase.siteDb.Query<int>(query, _urun).FirstOrDefault();

        }


        public bool urunDetayInsert(URUN_DETAY _detay)
        {
            string query = @"INSERT INTO [dbo].[URUN_DETAY]
                                   ([aciklama]
                                   ,[ozellikler]
                                   ,[ozet_ozellikler]
                                   ,[kargo_suresi]
                                   ,[kargo]
                                   ,[markaID_id]
                                   ,[urunID_id])
                             VALUES
                                   (@aciklama
                                   ,@ozellikler
                                   ,@ozet_ozellikler
                                   ,@kargo_suresi
                                   ,@kargo
                                   ,@markaID_id
                                   ,@urunID_id)";

            MyDatabase.siteDb.Query(query, _detay);

            return true;
        }


        public bool urunResimInsert(URUN_RESIM _resim)
        {
            string query = @"INSERT INTO [dbo].[URUN_RESIM]
                                    ([url]
                                    ,[image]
                                    ,[isActive]
                                    ,[urunID_id])
                             VALUES
                                    (@url
                                    ,@image
                                    ,@isActive
                                    ,@urunID_id)";

            MyDatabase.siteDb.Query(query, _resim);

            return true;
        }


        public bool kategoriListInsert(KATEGORILIST _kategori)
        {
            string query = @"INSERT INTO [dbo].[KATEGORILIST]
                                          ([anakategoriAD]
                                          ,[kategoriAD]
                                          ,[altkategoriAD]
                                          ,[isActive]
                                          ,[altkategoriID_id]
                                          ,[anakategoriID_id]
                                          ,[kategoriID_id]
                                          ,[urunID_id])
                                    VALUES
                                          (@anakategoriAD
                                          ,@kategoriAD
                                          ,@altkategoriAD
                                          ,@isActive
                                          ,@altkategoriID_id
                                          ,@anakategoriID_id
                                          ,@kategoriID_id
                                          ,@urunID_id)";

            MyDatabase.siteDb.Query(query, _kategori);

            return true;
        }


        public List<MARKA> getMarkaList()
        {
            return MyDatabase.siteDb.Query<MARKA>("select * from MARKA").ToList();
        }


        public List<URUN> getUrunList()
        {
            return MyDatabase.siteDb.Query<URUN>("select * from URUN").ToList();
        }




    }
}
