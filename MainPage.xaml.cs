namespace MauiBorderThemeBinding
{
    public partial class MainPage : ContentPage
    {
        public MainPage() => InitializeComponent();

        private void ThemeButton_Clicked(object sender, EventArgs e)
            => Application.Current!.UserAppTheme = Application.Current!.UserAppTheme == AppTheme.Dark
                                                   ? AppTheme.Light : AppTheme.Dark;

    }
}
