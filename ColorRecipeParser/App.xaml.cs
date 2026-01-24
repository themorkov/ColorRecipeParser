using ColorRecipeParser;

namespace ColorRecipeParser
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new MainPage())
            {
                Width = 420,
                Height = 680
            };

            return window;
        }
    }
}
