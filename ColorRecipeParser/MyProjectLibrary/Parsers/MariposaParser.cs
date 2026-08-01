using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

using UglyToad.PdfPig;
using static System.Net.Mime.MediaTypeNames;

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
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigJson", "mariposaConfig.json");
            using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = await JsonSerializer.DeserializeAsync<List<RawMix>>(fs, options);
            using (PdfDocument mariposa = PdfDocument.Open(pdfStream))
            {

                
                foreach (var page in mariposa.GetPages())
                {
                    fullText += string.Join(" ", page.GetWords().Select(w => w.Text));
                }
                //Сохраняет файл, распарсеного pdf для проверки при обнаружении проблем с парсингом
                //using (StreamWriter sw = new StreamWriter("C:\\example.txt",false))
                //{
                //    sw.WriteLine(fullText);
                //}
            }
            var regex = new Regex(@"(?<Mix>T\w{2}[0-9]{2,3}).*?(?<Weight>\d+,\d+)\s+\d+,\d+|(?<Mix>BSM[0-9]{2}).*?(?<Weight>\d+,\d+)\s+\d+,\d+", RegexOptions.Compiled);
            var matches = regex.Matches(fullText);
            foreach (Match match in matches)
            {
                // Преобразуем "0,0" в число 0.0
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
                if(article != null)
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
