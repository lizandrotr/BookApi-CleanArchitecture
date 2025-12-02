using Application.Interfaces;
using System.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ISBNWebService;

namespace Infrastructure.ExternalServices.soap
{
    public class IsbnValidatorService : IIsbnValidator
    {
        public Task<bool> ValidateAsync(string isbn)
        {
            // Mock 
            if (string.IsNullOrWhiteSpace(isbn))
                return Task.FromResult(false);

            return Task.FromResult(isbn.Length == 13);
        }
    }
}
