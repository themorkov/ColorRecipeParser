
using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace ColorRecipeParser.MyProjectLibrary.Model
{
    /// <summary>
    /// Класс для компонентов рецепта, отражающихся в программе
    /// </summary>
    public class RawMix : INotifyPropertyChanged
    {
        private double weight;
        public string AppName { get; set; }
        public string Article1c { get; set; }
        public double Weight
        {
            get { return weight; }
            set
            {
                weight = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }

    }
}
