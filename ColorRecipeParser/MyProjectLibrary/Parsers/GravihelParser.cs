using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;

namespace ColorRecipeParser.MyProjectLibrary.Parsers
{
    /// <summary>
    /// Класс реализующий  интерфейс IRecipeParser для парсинга pdf рецепта от Gravihel
    /// </summary>
    public class GravihelParser : IRecipeParser
    {
        string IRecipeParser.ResourceName => "Gravihel";
        public async Task<List<RawMix>> ParseAsync(Stream pdfStream)
        {
            var results = new List<RawMix>();
            ///Изучить структуру рецепта и написать реализацию

            await Task.Delay(100); 

            return results;
        }
    }
}
