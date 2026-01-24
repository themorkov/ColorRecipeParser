using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ColorRecipeParser.MyProjectLibrary.Model
{
    /// <summary>
    /// Класс для компонентов рецепта, отражающихся в программе
    /// </summary>
    public class RawMix
    {
        public string Code { get; set; }
        public double Weight { get; set; }
    }
}
