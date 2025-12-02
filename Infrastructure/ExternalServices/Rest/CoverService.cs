using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.ExternalServices.Rest
{
    public class CoverService : ICoverService
    {
        private readonly HttpClient _http;

        public CoverService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string?> GetCoverUrlAsync(string isbn)
        {
            var url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";

            var data = await _http.GetFromJsonAsync<Dictionary<string, dynamic>>(url);

            if (data == null || !data.ContainsKey($"ISBN:{isbn}"))
                return null;

            try
            {
                return data[$"ISBN:{isbn}"]["cover"]["large"];
            }
            catch
            {
                return null;
            }
        }
    }
}
