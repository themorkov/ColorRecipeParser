using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using System.Globalization;
using System.Text.Json;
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
            using (PdfDocument standox = PdfDocument.Open(pdfStream))
            {
                var page = standox.GetPage(1);
                fullText = string.Join(" ", page.GetWords().Select(w => w.Text));

            }

            var regex = new Regex(@"\d{1,2}\s(?<Mix>\w{2}[0-9]{3})[a-zA-Z>=\s]+(?<Weight>\d+,\d+)\s\d+,\d+\s|\d{1,2}[a-zA-Z>=\s]+(?<Weight>\d+,\d+)\s\d+,\d+\s(?<Mix>\w{2}[0-9]{3})\s", RegexOptions.Compiled);
            var matches = regex.Matches(fullText);
            
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigJson", "standoxConfig.json");
            using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = await JsonSerializer.DeserializeAsync<List<RawMix>>(fs, options);
            foreach (Match match in matches)
            {
                // Преобразуем запятые в точки
                string rawWeight = match.Groups["Weight"].Value.Replace(',', '.');
                string article = null;
                //цикл проверки наличия артикула в файле конфигурации
                foreach (var component in result)
                {
                    if (component.AppName == match.Groups["Mix"].Value)
                    {
                        article = component.Article1c;
                        break;
                    }
                }
                if (article != null)
                {
                    if (double.TryParse(rawWeight, NumberStyles.Any, CultureInfo.InvariantCulture, out double weight))
                    {

                        results.Add(new RawMix
                        {
                            AppName = match.Groups["Mix"].Value,
                            Article1c = article,
                            // Преобразуем граммы в килограммы, округляем и оставляем три знака после запятой 
                            Weight = Math.Round((weight + 1) / 1000.0, 3)
                        });
                    }
                }
                else
                {
                    results.Add(new RawMix
                    {
                        AppName = "НЕ НАЙДЕН (" + match.Groups["Mix"].Value + ")",
                        Weight = -1.1
                    });
                }
                    
            }

            return results;
        }
    }
}
