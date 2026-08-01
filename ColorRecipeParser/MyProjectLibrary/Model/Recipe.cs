using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;


namespace ColorRecipeParser.MyProjectLibrary.Model
{
    /// <summary>
    /// Основной класс рецептуры
    /// </summary>
    public class Recipe : INotifyPropertyChanged
    {
        private string status;
        public string Name { get; set;} = $"{Random.Shared.Next(0, 100000):D5}";

        //private string Address = "\\\\DESKTOP-7QQKKDE\\Users\\user\\Desktop\\рецепты\\";
        private string Type = ".xml";

        public string Status
        {
            get { return status; }
            set
            {
                status = value;
                OnPropertyChanged();
            }

        }
        XDocument xFinalRecipe = new XDocument();
        XElement xRecipe =new XElement("recipe");
        /// <summary>
        /// По хорошему создать перегружаемый метод, в зависимости от выбранного протокола отправки
        /// </summary>
        /// <param name="recipe"></param>
        public void SendRecipe(ObservableCollection<RawMix> recipe, string Address)
        {
            
            foreach(RawMix product in recipe)
            {
                string article = product.Article1c;
                double weight = product.Weight;
                XElement xProduct = new XElement("product");
                XElement xArticle = new XElement("article", article);
                XElement xCount = new XElement("count", weight);
                xProduct.Add(xArticle);
                xProduct.Add(xCount);
                xRecipe.Add(xProduct);
            }
            xFinalRecipe.Add(xRecipe);
            xFinalRecipe.Save(Address+Name+Type);
            return;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

    }
    
}
