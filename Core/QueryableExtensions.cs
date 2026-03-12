using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    using Core.Entities;
    using System.Linq;

    public static class QueryableExtensions
    {
        public static IQueryable<Name> SearchWithTurkish(this IQueryable<Name> query, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return query;

            // 1. Kullanıcının girdiği kelimeyi küçük harfe ve İngilizceye çeviriyoruz
            var searchPattern = keyword.ToLower()
                .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                .Trim();

            // 2. EF Core bu sorguyu SQL'deki LOWER() ve REPLACE() fonksiyonlarına dönüştürecektir.
            // Veritabanında hiçbir ayar yapmana gerek kalmaz.
            return query.Where(x =>
                x.NameTitle.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.NameDesc.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
                ||
                x.ShortDesc.ToLower()
                    .Replace("ç", "c").Replace("ğ", "g").Replace("ı", "i")
                    .Replace("ö", "o").Replace("ş", "s").Replace("ü", "u")
                    .Contains(searchPattern)
            );
        }
    }
}
