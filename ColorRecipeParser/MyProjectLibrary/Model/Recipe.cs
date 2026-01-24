using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColorRecipeParser.MyProjectLibrary.Model
{
    /// <summary>
    /// Основной класс рецептуры
    /// </summary>
    public class Recipe
    {
        public string Name { get; set; } = $"Рецепт-{Random.Shared.Next(0, 100000):D5}";
        public string Status { get; set; } = "Загружен";
        /// <summary>
        /// Создать перегружаемый метод, в зависимости от выбранного протокола отправки
        /// </summary>
        /// <param name="recipes"></param>
        public void SendRecipe(ObservableCollection<RawMix> recipes)
        {
            return;
        }
    }
    
}
