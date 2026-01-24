using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;
using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using System.IO;
using System.Text.RegularExpressions;
using System.Globalization;

namespace ColorRecipeParser.MyProjectLibrary.Parsers
{
    /// <summary>
    /// Класс реализующий  интерфейс IRecipeParser для парсинга pdf рецепта от Mariposa
    /// </summary>
    public class MariposaParser : IRecipeParser
    {
        string IRecipeParser.ResourceName => "Mariposa";
        public async Task<List<RawMix>> ParseAsync(Stream pdfStream)
        {
            var results = new List<RawMix>();
            string fullText = "";
            using (PdfDocument mariposa = PdfDocument.Open(pdfStream))
            {
                var page = mariposa.GetPage(1);
                fullText = string.Join(" ", page.GetWords().Select(w => w.Text));
               
            }
           
            var regex = new Regex(@"(T[A-Z0-9]{4}).*?(\d+,\d+)\s+\d+,\d+", RegexOptions.Compiled);

            var matches = regex.Matches(fullText);

            foreach (Match match in matches)
            {
                // Преобразуем "8,4" в число 8.4
                string rawWeight = match.Groups[2].Value.Replace(',', '.');

                if (double.TryParse(rawWeight, NumberStyles.Any, CultureInfo.InvariantCulture, out double weight))
                {
                    results.Add(new RawMix
                    {
                        Code = match.Groups[1].Value,
                        Weight = weight               
                    });
                }
            }
            
            return results;
        }
    }
}
