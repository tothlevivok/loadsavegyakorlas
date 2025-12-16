using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using AvaloniaApplication3.Model;
using AvaloniaApplication3.Persistance;
using AvaloniaApplication3.ViewModels;
using AvaloniaApplication3.Views;

namespace AvaloniaApplication3;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);
        TextDataAccess dataAccess = new TextDataAccess();
        MainModel mainModel = new MainModel(dataAccess);
        MainViewModel viewModel = new MainViewModel(mainModel);
        MainView view = new MainView();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel,
                Content = view
            };
            viewModel.SaveEvent += async (s, e) =>
            {
                TopLevel topLevel = TopLevel.GetTopLevel(view);
                var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    SuggestedFileName = "person.txt",
                    DefaultExtension = "txt",
                    Title = "Save Person Data"
                });
                if (file is not null)
                {
                    await mainModel.Save(file.Path.AbsolutePath);
                }
            };

            viewModel.LoadEvent += async (s, e) =>
            {
                TopLevel topLevel = TopLevel.GetTopLevel(view);
                var file = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions {
                    Title = "Load Person Data",
                    AllowMultiple = false
                });
                if (file is not null)
                {
                    await mainModel.Load(file[0].Path.AbsolutePath);
                }
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainViewModel(mainModel)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
