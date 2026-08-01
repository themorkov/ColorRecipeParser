using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using Microsoft.Windows.Security.AccessControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ColorRecipeParser.MyProjectLibrary.Parsers
{
    /// <summary>
    /// Класс реализующий  интерфейс IRecipeParser для парсинга xml рецепта от Gravihel
    /// </summary>
    public class GravihelParser : IRecipeParser
    {
        string IRecipeParser.ResourceName => "Gravihel";
        public async Task<List<RawMix>> ParseAsync(Stream fileStream)
        {
            var results = new List<RawMix>();
            XDocument xfile = XDocument.Load(fileStream);
            XElement? xmlData = xfile.Element("XmlData");
            XElement? session = xmlData.Element("Session");
            XElement? color_data = session.Element("Color_data");
            //string colorCode = (string)color_data.Element("Mobicode");//на случай если надо сохранить название рецепта
            XElement? formulation = session.Element("Formulation");
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigJson", "gravihelConfig.json");
            using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = await JsonSerializer.DeserializeAsync<List<RawMix>>(fs, options);
            foreach (XElement mixElement in formulation.Elements("Mix"))
            {
                string mix = (string)mixElement.Element("Mix_name");
                string article = null;
                foreach (var component in result)
                {
                    if(component.AppName == mix)
                    {
                        article = component.Article1c;
                        break;
                    }
                }
                double weight = (double)mixElement.Element("Mix_qty");
                if (article != null)
                {
                    results.Add(new RawMix
                    {
                        AppName = mix,
                        Article1c = article,
                        // Преобразуем граммы в килограммы, округляем и оставляем три знака после запятой 
                        Weight = Math.Round((weight + 1) / 1000.0, 3)
                    });
                }
                else
                {
                    results.Add(new RawMix
                    {
                        AppName = "НЕ НАЙДЕН (" + mix + ")", 
                        Weight = -1.1
                    });
                }
                
            }

            return results;
        }
    }
}
