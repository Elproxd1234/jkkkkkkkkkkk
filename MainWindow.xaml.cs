using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using IgnisOptimizer.Services;
using IgnisOptimizer.ViewModels;
using IgnisOptimizer.Views;

namespace IgnisOptimizer;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private TweakProgressWindow? _progressWindow;

    public MainWindow()
    {
        InitializeComponent();
        var logger = new SessionLogger();
        var engine = new OptimizationEngine(logger)
        {
            ConfirmContinueWithoutRestorePoint = message => MessageBox.Show(this,
                $"{message}\n\n¿Quieres continuar sin un punto de restauración?",
                "No se pudo crear el punto de restauración", MessageBoxButton.YesNo,
                MessageBoxImage.Warning) == MessageBoxResult.Yes
        };
        engine.ProgressChanged += (index, status, total) => Dispatcher.Invoke(() =>
        {
            if (_progressWindow is { IsVisible: true, IsOperationComplete: false })
                _progressWindow.UpdateStep(index, status, total);
        });
        _viewModel = new MainViewModel(engine)
        {
            ConfirmToggle = (definition, applying) => ConfirmToggle(definition, applying, engine),
            ShowDetails = ShowDetails,
            OperationStarted = (definition, applying) =>
            {
                if (_progressWindow is { IsVisible: true, IsOperationComplete: false })
                    throw new InvalidOperationException("Ya hay una operación en curso; no se iniciará otra en paralelo.");
                if (_progressWindow is { IsVisible: true, IsOperationComplete: true })
                    _progressWindow.Close();
                _progressWindow = new TweakProgressWindow(definition, applying) { Owner = this };
                _progressWindow.Show();
            },
            OperationFinished = (success, message) => Dispatcher.Invoke(() =>
                _progressWindow?.MarkCompleted(success, string.IsNullOrWhiteSpace(message) ? "Revisa el log de sesión para más información." : message)),
            ShowMessage = message => MessageBox.Show(this, message, "Ignis Optimizer", MessageBoxButton.OK,
                MessageBoxImage.Warning)
        };
        DataContext = _viewModel;
        Loaded += MainWindow_Loaded;
        UpdatePageVisibility();
        _viewModel.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(MainViewModel.IsOptimizationsPage))
                UpdatePageVisibility();
        };
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_progressWindow is { IsVisible: true, IsOperationComplete: false })
        {
            e.Cancel = true;
            MessageBox.Show(this,
                "Hay una optimización en curso. Espera a que termine la aplicación o la reversión antes de cerrar Ignis.",
                "Operación en curso", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        OptimizationsPage.IsEnabled = false;
        try
        {
            await _viewModel.InitializeAsync();
            OptimizationsPage.IsEnabled = true;
        }
        catch (Exception ex)
        {
            OptimizationsPage.IsEnabled = false;
            MessageBox.Show(this, $"No se pudo inicializar Ignis Optimizer.\n\nPor seguridad, los controles de optimización quedan bloqueados.\n\n{ex.Message}",
                "Error de inicio", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private bool ConfirmToggle(Models.TweakDefinition definition, bool applying, OptimizationEngine engine)
    {
        IReadOnlyList<string> preview;
        try
        {
            preview = engine.BuildChangePreview(definition, applying);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"No se pudo leer el estado actual de Windows para preparar una confirmación fiable. No se realizará ningún cambio.\n\n{ex.Message}",
                "No se pudo verificar el estado", MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }

        var changes = string.Join(Environment.NewLine, preview.Select(x => "• " + x));
        var warning = definition.IsRisky
            ? $"\n\nADVERTENCIA:\n{definition.RiskDescription}\n"
            : string.Empty;
        var action = applying ? "ACTIVAR" : "DESACTIVAR Y RESTAURAR";
        var text = $"{action}: {definition.Name}\n\n{definition.ShortDescription}{warning}\nCambios exactos (antes → después):\n{changes}\n\nIgnis guardará los valores originales y verificará cada cambio. ¿Continuar?";
        return MessageBox.Show(this, text, "Confirmar optimización", MessageBoxButton.YesNo,
            definition.IsRisky ? MessageBoxImage.Warning : MessageBoxImage.Question) == MessageBoxResult.Yes;
    }

    private void ShowDetails(Models.TweakDefinition definition)
    {
        var window = new TweakDetailsWindow(definition) { Owner = this };
        window.ShowDialog();
    }

    private void UpdatePageVisibility()
    {
        OptimizationsPage.Visibility = _viewModel.IsOptimizationsPage ? Visibility.Visible : Visibility.Collapsed;
        PlaceholderPage.Visibility = _viewModel.IsOptimizationsPage ? Visibility.Collapsed : Visibility.Visible;
    }

    private void TopBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && IsInsideButton(source))
            return;

        if (e.ClickCount == 2)
            Maximize_Click(this, new RoutedEventArgs());
        else if (e.ChangedButton == MouseButton.Left)
            DragMove();
    }

    private static bool IsInsideButton(DependencyObject source)
    {
        DependencyObject? current = source;
        while (current is not null)
        {
            if (current is ButtonBase) return true;
            current = current is System.Windows.Media.Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);
        }
        return false;
    }

    private void ViewAll_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;
        FindSectionScrollViewer(this, button.DataContext)?.ScrollToRightEnd();
    }

    private void ScrollSection_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;
        var sectionContext = button.DataContext;
        var scrollViewer = FindSectionScrollViewer(this, sectionContext);
        if (scrollViewer is null) return;
        var delta = string.Equals(button.Tag?.ToString(), "right", StringComparison.OrdinalIgnoreCase) ? 650 : -650;
        scrollViewer.ScrollToHorizontalOffset(Math.Max(0, scrollViewer.HorizontalOffset + delta));
    }

    private static ScrollViewer? FindSectionScrollViewer(DependencyObject root, object? dataContext)
    {
        if (root is ScrollViewer viewer && ReferenceEquals(viewer.DataContext, dataContext))
            return viewer;
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var found = FindSectionScrollViewer(VisualTreeHelper.GetChild(root, i), dataContext);
            if (found is not null) return found;
        }
        return null;
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void Maximize_Click(object sender, RoutedEventArgs e)
        => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
