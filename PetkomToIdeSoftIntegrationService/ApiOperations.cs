using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace PetkomToIdeSoftIntegrationService
{
    public class ApiOperations
    {
        public string Get(string aut, string url)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aut);
                    //requestMessage.Headers.Add("authorization", aut);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return responseAsString;
        }
        public string Get(string url)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Get, url);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return responseAsString;
        }
        public string Post<T>(string aut, string url, List<T> t)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    string json = JsonConvert.SerializeObject(t);
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    requestMessage.Headers.Add("Authorization", aut);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return responseAsString;
        }
        public string Post(string aut, string url, object t)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    string json = JsonConvert.SerializeObject(t);
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aut);
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    //requestMessage.Headers.Add("Authorization", aut);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(ex.Message);
            }
            return responseAsString;
        }
        public string PostAut(string url, TokenPost t)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    //string json = $"?grant_type={t.grant_type}&client_id={t.client_id}&client_secret={t.client_secret}&refresh_token={t.refresh_token}";
                    string json = JsonConvert.SerializeObject(t);
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return responseAsString;
        }
        public string Put<T>(string aut, string url, List<T> t)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    string json = JsonConvert.SerializeObject(t);
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Put, url);
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    requestMessage.Headers.Add("Authorization", aut);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return responseAsString;
        }
        public string Put(string aut, string url, object t)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {
                    string json = JsonConvert.SerializeObject(t);
                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Put, url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aut);
                    requestMessage.Content = new StringContent(json, Encoding.UTF8, "application/json");
                    //requestMessage.Headers.Add("Authorization", aut);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return null;
            }
            return responseAsString;
        }

        public string Delete(string aut, string url)
        {
            string responseAsString = "";
            try
            {

                using (var client = new HttpClient())
                {

                    HttpRequestMessage requestMessage = new HttpRequestMessage(HttpMethod.Delete, url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", aut);
                    //requestMessage.Headers.Add("Authorization", aut);
                    requestMessage.Headers.Add("Accept", "application/json");
                    HttpResponseMessage response = client.SendAsync(requestMessage).Result;
                    responseAsString = response.Content.ReadAsStringAsync().Result;

                }

            }
            catch (Exception ex)
            {
                return JsonConvert.SerializeObject(ex.Message);
            }
            return responseAsString;
        }
    }
}