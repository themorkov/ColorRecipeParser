namespace ColorRecipeParser;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Text.Json;
using ColorRecipeParser.MyProjectLibrary.Interfaces;
using ColorRecipeParser.MyProjectLibrary.Model;
using ColorRecipeParser.MyProjectLibrary.Parsers;
//Для добавления в название рецепта информации о краске, добавить отправление ссылки на currentrecipe в класс парсера 
public partial class MainPage : ContentPage
{

    private IRecipeParser currentParser; //объявление переменной которая будет содержать выбранный парсер
    private ImageSource currentImageSource = "standoxlogo.png"; //переменная источника логотипа
    public ObservableCollection<RawMix> ScannedComponents { get; set; } = new();//объявление коллеции, которая будет содержать распарсеный рецепт
    public ObservableCollection<ContainerList> AvailableContainers {  get; set; } = new();//объявление коллекции содержащей тару
    public ObservableCollection<BinderList> AvailableBinders { get; set; } = new();//объявление коллекции содержащей биндеры
    public Recipe currentRecipe { get; set; } = new Recipe { Status = "" };
    public ObservableCollection<Recipe> HistoryRecipes { get; set; } = new(); //объявление коллекции содержащей рецепты для окна статуса рецептур
    public string targetAddress;//переменная для записи адреса из файла конфигурации
    /// <summary>
    /// Свойство обновления логотипа выбранного ресурса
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
        string appConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ConfigJson", "appConfig.json");
        if (!File.Exists(appConfigPath))
        {
            await DisplayAlert("Ошибка", "Файл конфигурации appConfig не был открыт.", "OK");
            return;
        }
        try
        {
            using FileStream fs = new FileStream(appConfigPath, FileMode.Open, FileAccess.Read);
            using JsonDocument doc = await JsonDocument.ParseAsync(fs);
            targetAddress = doc.RootElement.GetProperty("localAddress").GetString();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка данных", "Файл конфигурации appConfig поврежден или имеет неверный формат.", "OK");
        }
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
                foreach (var container in result)
                {

                    AvailableContainers.Add(container);
                }
                ///по умолчанию выбран контейнер под индексом 0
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
                ///по умолчанию выбран биндер под индексом 0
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
        //первый в списке ресурс по умолчанию
        SourcePicker.SelectedIndex = 0;
        _=ShowExtras();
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
            case "Normix":
                CurrentImageSource = "normixlogo.png";
                SourcePicker.SelectedIndex = 3;
                break;
        }
    }
    /// <summary>
    /// метод обработки нажатия на кнопку открыть рецепт
    /// </summary>
    async void ClickedOpenRecipeBtn(object sender, EventArgs e)
    {
        if(currentRecipe.Status != "Отправлен")
        {
            HistoryRecipes.Remove(currentRecipe);
        }
        currentRecipe = new Recipe();
        PickOptions options = new PickOptions { FileTypes = FilePickerFileType.Pdf };
        // Выбираем парсер и тип открываемого файла в зависимости от индекса в списке
        switch (SourcePicker.SelectedIndex)
        {
            case 0:
                currentParser = new StandoxParser(); break;
            case 1:
                currentParser = new MariposaParser(); break;
            case 2:
                currentParser = new GravihelParser();
                //переопределяем фильтр для gravihel и открываем теперь только xml файлы, т.к. pdf рецепт gravihel плохо структурирован
                options.FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
            { DevicePlatform.WinUI, new[] { ".xml" } }
        });
                break;
            case 3:
                currentParser = new NormixParser(); break;
        }
        //открываем окно проводника для выбора файла
        // при открытии пользователем файла в окне переменная result будет содержать путь к файлу, если нет то null
        FileResult result = await FilePicker.PickAsync(options);
        if (result != null)
        {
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
                        //Настроить логику корректности статуса
                        currentRecipe.Status = "Загружен";
                        HistoryRecipes.Insert(0, currentRecipe);
                        ;

                    }
                }
                await DisplayAlert("Готово", "Парсинг завершен. Проверьте рецепт.", "OK");

            }
        }
    }
    async void ClickedAddRecipeBtn(object sender, EventArgs e)
    {
        //Добавить метод для кнопки добавление рецепт в существующий
        if (ScannedComponents.Count > 0 && currentRecipe.Status != "Отправлен")
        {
            PickOptions options = new PickOptions { FileTypes = FilePickerFileType.Pdf };
            // Выбираем парсер и тип открываемого файла в зависимости от индекса в списке
            switch (SourcePicker.SelectedIndex)
            {
                case 0:
                    currentParser = new StandoxParser(); break;
                case 1:
                    currentParser = new MariposaParser(); break;
                case 2:
                    currentParser = new GravihelParser();
                    //переопределяем фильтр для gravihel и открываем теперь только xml файлы, т.к. pdf рецепт gravihel плохо структурирован
                    options.FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".xml" } }
        });
                    break;
            }
            //открываем окно проводника для выбора файла
            // при открытии пользователем файла в окне переменная result будет содержать путь к файлу, если нет то null
            FileResult result = await FilePicker.PickAsync(options);
            if (result != null)
            {
                if (currentParser != null)
                {
                    // Открываем поток выбранного в окне файла
                    using (Stream fileStream = await result.OpenReadAsync())
                    {
                        // Запускаем парсер
                        var parsedItems = await currentParser.ParseAsync(fileStream);
                        if (parsedItems != null && parsedItems.Count > 0)
                        {
                            foreach (var item in parsedItems)
                            {
                                //добавление в отрадаемый список, распарсенных компонентов
                                ScannedComponents.Add(item);
                            }
                            //Настроить логику корректности статуса
                            currentRecipe.Status = "Обновлен";
                            //HistoryRecipes.Insert(0, currentRecipe);
                            ;

                        }
                    }
                    await DisplayAlert("Готово", "Парсинг завершен. Проверьте рецепт.", "OK");

                }
            }
        }
        
    }
    /// <summary>
    /// Метод удаления элемента рецепта из коллекции
    /// </summary>
    void DeleteMixBtn(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var element = (RawMix)button.BindingContext;
        ScannedComponents.Remove(element);
        if (ScannedComponents.Count == 0)
        {
            HistoryRecipes.Remove(currentRecipe);
            currentRecipe = new();
        }
        
    }
    /// <summary>
    /// Метод удаления отображаемого рецепта
    /// </summary>
    async void ClickedDeleteRecipeBtn(object sender, EventArgs e)
    {
        ScannedComponents.Clear();
        if (currentRecipe.Status != "Отправлен")
        {
            HistoryRecipes.Remove(currentRecipe);
        }
        currentRecipe = new();
    }
    /// <summary>
    /// Метод удаления истории рецептов из окна статуса
    /// </summary>
    void ClickedDeleteHistoryRecipes(object sender, EventArgs e)
    {
        if(currentRecipe.Status == "Загружен")
        {
            var toRemove = HistoryRecipes.Where(r => r.Status != "Загружен").ToList();

            foreach (var recipe in toRemove)
            {
                HistoryRecipes.Remove(recipe);

            }
        }
        else
        {
            currentRecipe = new();
            HistoryRecipes.Clear();
            ScannedComponents.Clear ();
        } 
    }

    /// <summary>
    /// Метод события нажатия кнопки "добавить биндер"
    /// </summary>
    void ClickedAddBinderBtn(object sender, EventArgs e) 
    {
        if(ScannedComponents.Count > 0)
        {
            if (BinderPicker.SelectedItem is BinderList selectedBinder)
            {
                var found = ScannedComponents.FirstOrDefault(x => x.AppName == selectedBinder.AppName);

                if (found != null)
                {
                    found.Weight += 0.01;
                }
                else
                {
                    RawMix newBinder = new RawMix
                    {
                        AppName = selectedBinder.AppName,
                        Article1c = selectedBinder.Article1c,
                        Weight = selectedBinder.Count
                    };
                    //добавляем в отображаемую коллекцию выбраный биндер
                    ScannedComponents.Add(newBinder);
                }
            }
            
        }
        else
        {
            if (BinderPicker.SelectedItem is BinderList selectedBinder)
            {
                var found = ScannedComponents.FirstOrDefault(x => x.AppName == selectedBinder.AppName);

                if (found != null)
                {
                    found.Weight += 0.01;
                }
                else
                {
                    RawMix newBinder = new RawMix
                    {
                        AppName = selectedBinder.AppName,
                        Article1c = selectedBinder.Article1c,
                        Weight = selectedBinder.Count
                    };
                    //добавляем в отображаемую коллекцию выбраный биндер
                    ScannedComponents.Add(newBinder);
                }
            }
            currentRecipe = new Recipe();
            currentRecipe.Status = "Загружен";
            HistoryRecipes.Insert(0, currentRecipe);
        }

    }
    /// <summary>
    /// Метод события нажатия кнопки "добавить контейнер"
    /// </summary>
    void ClickedAddContainerBtn(object sender, EventArgs e)
    {
        if(ScannedComponents.Count > 0)
        {
            if (ContainerPicker.SelectedItem is ContainerList selectedContainer)
            {
                var found = ScannedComponents.FirstOrDefault(x => x.AppName == selectedContainer.AppName);
                if (found != null)
                {
                    found.Weight += 1;
                }
                else
                {
                    RawMix newContainer = new RawMix
                    {
                        AppName = selectedContainer.AppName,
                        Article1c = selectedContainer.Article1c,
                        Weight = selectedContainer.Count
                    };
                    //добавляем в отображаемую коллекцию выбраный контейнер
                    ScannedComponents.Add(newContainer);
                }

            }
            
        }
        else
        {
            if (ContainerPicker.SelectedItem is ContainerList selectedContainer)
            {
                var found = ScannedComponents.FirstOrDefault(x => x.AppName == selectedContainer.AppName);
                if (found != null)
                {
                    found.Weight += 1;
                }
                else
                {
                    RawMix newContainer = new RawMix
                    {
                        AppName = selectedContainer.AppName,
                        Article1c = selectedContainer.Article1c,
                        Weight = selectedContainer.Count
                    };
                    //добавляем в отображаемую коллекцию выбраный контейнер
                    ScannedComponents.Add(newContainer);
                }

            }
            currentRecipe = new Recipe();
            currentRecipe.Status = "Загружен";
            HistoryRecipes.Insert(0, currentRecipe);
        }

    }
    /// <summary>
    /// Метод отбработки события нажатия отправить рецепт
    /// </summary>
    void ClickedSendRecipeBtn(object sender, EventArgs e)
    {
        if(currentRecipe.Status !="Отправлен")
        {
            if (ScannedComponents.Count > 0)
            {
                if (ScannedComponents.Any(x => x.Weight == -1.1))
                {
                    DisplayAlert("ОШИБКА!!!", "Рецепт содержит некорректные данные.", "OK");
                }
                else
                {
                    currentRecipe.Status = "Отправлен";
                    currentRecipe.SendRecipe(ScannedComponents, targetAddress);
                }
            }
            else
            {
                DisplayAlert("!!!", $"Пустой список.", "OK");
            }
        }
        else
        {
            DisplayAlert("!!!", $"Рецепт {currentRecipe.Name} был уже отправлен.", "OK");
        }
        

    }
    /// <summary>
    /// Метод изменения названия рецепта
    /// </summary>
    async void ClickedChangeRecipeNameBtn(object sender, EventArgs e)
    {
        if (ScannedComponents.Count <= 0)
        {
            await DisplayAlert("!!!", $"Список пуст.", "OK");
        }
        else
        {
            if (currentRecipe.Status == "Отправлен")
            {
                await DisplayAlert("!!!", $"Рецепт {currentRecipe.Name} был уже отправлен.", "OK");
            }
            else
            {
                string newRecipeName = await DisplayPromptAsync("Смена названия рецепта", "Введите новое название рецепта");
                if(newRecipeName != null & newRecipeName !="")
                {
                    HistoryRecipes.Remove(currentRecipe);
                    currentRecipe.Name = newRecipeName;
                    HistoryRecipes.Insert(0, currentRecipe);
                    //добавить проверку на пробелы и минимальное колличество символов, типа валидация корректного ввода
                    //так как сейчас при вводе пробелов, рецепт состоит из пробелов, что не есть гуд

                }
                else
                {
                    await DisplayAlert("!!!", $"Название не было изменено.", "OK");
                }
            }
        }
    }

}
