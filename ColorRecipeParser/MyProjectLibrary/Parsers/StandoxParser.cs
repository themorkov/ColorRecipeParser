using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using System.Globalization;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;

namespace ColorRecipeParser.MyProjectLibrary.Parsers
{
    /// <summary>
    /// Класс реализующий  интерфейс IRecipeParser для парсинга pdf рецепта от Standox
    /// </summary>
    public class StandoxParser :IRecipeParser
    {
        string IRecipeParser.ResourceName => "Standox";
        public async Task<List<RawMix>> ParseAsync(Stream pdfStream)
        {
            var results = new List<RawMix>();
            string fullText = "";
            //string path = @"C:\parsedSTNDX.txt";//delet after test
            using (PdfDocument standox = PdfDocument.Open(pdfStream))
            {
                var page = standox.GetPage(1);
                fullText = string.Join(" ", page.GetWords().Select(w => w.Text));
                //using (FileStream fs = new FileStream(path, FileMode.Create))//delete after test
                //{
                //    byte[] info = new UTF8Encoding(true).GetBytes(fullText);
                //    fs.Write(info, 0, info.Length);
                //}

            }

            var regex = new Regex(@"\d{1,2}\s(?<Mix>\w{2}[0-9]{3})[a-zA-Z>=0-9\s]+(?<Weight>\d+,\d+)\s\d+,\d+\s|\d{1,2}[a-zA-Z>=0-9\s]+(?<Weight>\d+,\d+)\s\d+,\d+\s(?<Mix>\w{2}[0-9]{3})\s", RegexOptions.Compiled);
            var matches = regex.Matches(fullText);

            foreach (Match match in matches)
            {
                // Преобразуем "8,4" в число 8.4
                string rawWeight = match.Groups["Weight"].Value.Replace(',', '.');

                if (double.TryParse(rawWeight, NumberStyles.Any, CultureInfo.InvariantCulture, out double weight))
                {
                    //логика округления
                    results.Add(new RawMix
                    {
                        Code = match.Groups["Mix"].Value,
                        Weight = weight
                    });
                }
            }

            return results;
        }
    }
}
