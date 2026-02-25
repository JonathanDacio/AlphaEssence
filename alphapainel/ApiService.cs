using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Text.Json;

namespace alphapainel
{
    public class ApiService
    {
        private static readonly HttpClient _client;
        private static readonly string _baseUrl = "http://localhost:5169/api/";

        static ApiService()
        {
            _client = new HttpClient { BaseAddress = new Uri(_baseUrl) };
            _client.DefaultRequestHeaders.Accept.Clear();
            _client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public static async Task<T?> GetAsync<T>(string endpoint)
        {
            try
            {
                var response = await _client.GetAsync(endpoint);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao acessar API (GET {endpoint}): {ex.Message}");
            }
        }

        public static async Task<T?> PostAsync<T>(string endpoint, object? data)
        {
            try
            {
                var response = await _client.PostAsJsonAsync(endpoint, data);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao acessar API (POST {endpoint}): {ex.Message}");
            }
        }

        public static async Task PutAsync(string endpoint, object? data)
        {
            try
            {
                var response = await _client.PutAsJsonAsync(endpoint, data);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao acessar API (PUT {endpoint}): {ex.Message}");
            }
        }

        public static async Task DeleteAsync(string endpoint)
        {
            try
            {
                var response = await _client.DeleteAsync(endpoint);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao acessar API (DELETE {endpoint}): {ex.Message}");
            }
        }

        public static async Task PatchAsync(string endpoint, object? data = null)
        {
            try
            {
                HttpResponseMessage response;
                if (data != null)
                {
                    response = await _client.PatchAsJsonAsync(endpoint, data);
                }
                else
                {
                    response = await _client.PatchAsync(endpoint, null);
                }
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao acessar API (PATCH {endpoint}): {ex.Message}");
            }
        }
    }
}
