namespace ColorRecipeParser;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Threading.Tasks;
using System.Text.Json;
using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using ColorRecipeParser.MyProjectLibrary.Parsers;
using System.ComponentModel;
using System.Security.Cryptography;

public partial class MainPage : ContentPage
{

    private IRecipeParser currentParser; //объявление переменной которая будет содержать выбранный парсер
    ImageSource currentImageSource = "standoxlogo.png"; //переменная источника логотипа
    public ObservableCollection<RawMix> ScannedComponents { get; set; } = new();//объявление коллеции, которая будет содержать распарсеный рецепт
    public ObservableCollection<ContainerList> AvailableContainers {  get; set; } = new();//объявление коллекции содержащей тару
    public ObservableCollection<BinderList> AvailableBinders { get; set; } = new();//объявление коллекции содержащей биндеры
    public Recipe currentRecipe { get; set; } = new Recipe { Status = "Ожидание" };
    public ObservableCollection<Recipe> HistoryRecipes { get; set; } = new();
   /// <summary>
   /// Метод присвоения источника логотипа
   /// </summary>
    public ImageSource CurrentImageSource 
    {
        get => currentImageSource;
        set
        {
            if (currentImageSource != value)
            {
                currentImageSource = value;
                OnPropertyChanged(nameof(CurrentImageSource));
            }
        }
    }
    /// <summary>
    /// Метод чтения json файлов: containersConfig и bindersConfig
    /// и отражения их содержимого в элементах Picker при открытии приложения
    /// </summary>
    /// <returns></returns>
    public async Task ShowExtras()
    {
        string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigJson", "containersConfig.json");
        if (!File.Exists(path))
        {
            await DisplayAlert("Ошибка", "Файл конфигурации containersConfig не был открыт.", "OK");
            return;
        }
        try
        {
            using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = await JsonSerializer.DeserializeAsync<List<ContainerList>>(fs, options);
            if (result != null)
            {
                foreach(var container in result)
                {
                    AvailableContainers.Add(container);
                }
                ///по умолчанию выбран контейнер под индексом 0, в данном случае 120гр
                ContainerPicker.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка данных", "Файл конфигурации поврежден или имеет неверный формат.", "OK");
        }
        path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigJson", "bindersConfig.json");
        if (!File.Exists(path))
        {
            await DisplayAlert("Ошибка", "Файл конфигурации bindersConfig не был открыт.", "OK");
            return;
        }
        try
        {
            using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var result = await JsonSerializer.DeserializeAsync<List<BinderList>>(fs, options);
            if (result != null)
            {
                foreach (var binder in result)
                {
                    AvailableBinders.Add(binder);
                }
                ///по умолчанию выбран биндер под индексом 0, в данном случае 888
                BinderPicker.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка данных", "Файл конфигурации поврежден или имеет неверный формат.", "OK");
        }
    }
    public MainPage()
    {
        //метод обрабатывает одноименный файлу кода , файл xaml для поиска элементов из кода
        InitializeComponent();
        BindingContext = this;
        HistoryRecipes.Add(currentRecipe);
        //standox как ресурс по умолчанию
        SourcePicker.SelectedIndex = 0;
        _ = ShowExtras();
    }
    /// <summary>
    /// метод для заполнения Picker элемента выбора источника рецепта для отображения логотипа и выбора парсера
    /// </summary>
    void PickerSelectedIndexChanged(object sender, EventArgs e)
    {
        switch (SourcePicker.SelectedItem?.ToString())
        {
            case "Standox":
                CurrentImageSource = "standoxlogo.png";
                SourcePicker.SelectedIndex = 0;
                break;

            case "Mariposa":
                CurrentImageSource = "mariposalogo.png";
                SourcePicker.SelectedIndex = 1;
                break;

            case "Gravihel":
                CurrentImageSource = "gravihellogo.png";
                SourcePicker.SelectedIndex = 2;
                break;
        }
    }
    /// <summary>
    /// метод обработки нажатия на кнопку открыть рецепт
    /// </summary>
    async void ClickedOpenRecipeBtn(object sender, EventArgs e)
    {
        var result = await FilePicker.PickAsync(new PickOptions { FileTypes = FilePickerFileType.Pdf });

        if (result != null)
        {
            // Выбираем парсер в зависимости от индекса в списке
            switch (SourcePicker.SelectedIndex)
            {
                case 0: currentParser = new StandoxParser(); break;
                case 1: currentParser = new MariposaParser(); break;
                case 2: currentParser = new GravihelParser(); break;
            }

            if (currentParser != null)
            {
                // Открываем поток выбранного в окне файла
                using (Stream fileStream = await result.OpenReadAsync())
                {
                    // Запускаем парсер
                    var parsedItems = await currentParser.ParseAsync(fileStream);
                    ScannedComponents.Clear();
                    
                    if (parsedItems != null && parsedItems.Count > 0)
                    {
                        foreach (var item in parsedItems)
                        {
                            //добавление в отрадаемый список, распарсенных компонентов
                            ScannedComponents.Add(item); 
                        }
                        //currentRecipe.Name = добавить рандомное число и данные о рецепте, например: 1032_Renault_KNA;
                        //последние две цифры принадлежат ресурсу standox 01, mariposa 02, gravihel 03, например
                        currentRecipe.Status = "Загружен";

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            var index = HistoryRecipes.IndexOf(currentRecipe);
                            if (index != -1)
                            {
                                HistoryRecipes.RemoveAt(index);
                                HistoryRecipes.Insert(index, currentRecipe);
                            }
                        });
                    }
                }
                await DisplayAlert("Готово", "Парсинг завершен. Проверьте рецепт.", "OK");
            }
        }
    }
    /// <summary>
    /// Метод события нажатия кнопки "добавить биндер"
    /// </summary>
    void ClickedAddBinderBtn(object sender, EventArgs e) 
    {
        if(BinderPicker.SelectedItem is BinderList selectedBinder)
        {
            RawMix newBinder = new RawMix
            {
                Code = selectedBinder.AppName,
                Weight = selectedBinder.Count
            };
            //добавляем в отображаемую коллекцию выбраный биндер(по умолчанию 888)
            ScannedComponents.Add(newBinder);
        }
    }
    /// <summary>
    /// Метод события нажатия кнопки "добавить контейнер"
    /// </summary>
    void ClickedAddContainerBtn(object sender, EventArgs e)
    {
        if (ContainerPicker.SelectedItem is ContainerList selectedContainer)
        {
            RawMix newContainer = new RawMix
            {
                Code = selectedContainer.AppName,
                Weight = selectedContainer.Count
            };
            //добавляем в отображаемую коллекцию выбраный контейнер(по умолчанию 120гр)
            ScannedComponents.Add(newContainer);
        }
    }
    /// <summary>
    /// Метод отбработки события нажатия отправить рецепт
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    void ClickedSendRecipeBtn(object sender, EventArgs e)
    {
        currentRecipe.SendRecipe(ScannedComponents);
        currentRecipe.Status = "Отправлен";
        var index = HistoryRecipes.IndexOf(currentRecipe);
        if (index != -1)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                HistoryRecipes.RemoveAt(index);
                HistoryRecipes.Insert(index, currentRecipe);
            });
        }
    }

}
