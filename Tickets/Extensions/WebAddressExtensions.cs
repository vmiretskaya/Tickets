using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tickets.Extensions
{
    public static class WebAddressExtensions
    {
        public static string ExtractDomain(this string webAddress)
        {
            var lastIndex = webAddress.LastIndexOf('.');

            return webAddress[lastIndex..];
        }
    }
}