
using SharedLibrary;
using System;
using System.Net.Http.Json;

namespace OneStreamClient.Services
{
    public class ProductService : IProductService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;
        public ProductService(HttpClient http, IConfiguration configuration)
        {
            _http = http;
            _config = configuration;
        }
        public async Task<List<Product>> List()
        {
            var apiurl = _config["Settings:ApiUrl1"] + "GetList";
            var result = await _http.GetFromJsonAsync<ResponseAPI<List<Product>>>(apiurl);

            if (result!.IsSuccess)
                return result.Value!;
            else
                throw new Exception(result.Message);
        }

        public async Task<Product> GetProduct(int productId)
        {
            var apiurl = _config["Settings:ApiUrl1"] + $"{productId}";
            var result = await _http.GetFromJsonAsync<ResponseAPI<Product>>(apiurl);

            if (result!.IsSuccess)
                return result.Value;
            else
                throw new Exception(result.Message);
        }

        public async Task<List<Category>> GetCategories()
        {
            var apiurl = _config["Settings:ApiUrl2"] + "GetAllCategories";
            var result = await _http.GetFromJsonAsync<List<Category>>(apiurl);

            if (result != null)
                return result;
            else
                throw new Exception();
        }

        public async Task<string> DeleteCategory(int id)
        {
            var apiurl = _config["Settings:ApiUrl2"] + id.ToString();
            //var result = await _http.GetFromJsonAsync<int>(apiurl);

            try
            {
                // Send the HTTP DELETE request
                HttpResponseMessage response = await _http.DeleteAsync(apiurl);

                // Throws an exception if the status code is not 2xx success
                response.EnsureSuccessStatusCode();

                Console.WriteLine($"Deleted successfully. Status: {response.StatusCode}");
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request failed: {e.Message}");
            }

            return "Success";
        }

        public async Task<string> AddCategory(Category category)
        {
            var apiurl = _config["Settings:ApiUrl2"] + $"AddCategory";
            try
            {
                // 3. Execute the HTTP POST request
                HttpResponseMessage response = await _http.PostAsJsonAsync(apiurl, category); 

                // 4. Handle the response
                if (response.IsSuccessStatusCode)
                {
                    string responseData = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Success! Response data:");
                    Console.WriteLine(responseData);
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request exception: {e.Message}");
            }

            return "Success";
        }

        public async Task<string> UpdateCategory(Category category)
        {
            var apiurl = _config["Settings:ApiUrl2"] + $"UpdateCategory";

            try
            {
                // 3. Execute the HTTP POST request
                HttpResponseMessage response = await _http.PostAsJsonAsync(apiurl, category);

                // 4. Handle the response
                if (response.IsSuccessStatusCode)
                {
                    string responseData = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Success! Response data:");
                    Console.WriteLine(responseData);
                }
                else
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
            }
            catch (HttpRequestException e)
            {
                Console.WriteLine($"Request exception: {e.Message}");
            }

            return "Success";

        }
    }
}
