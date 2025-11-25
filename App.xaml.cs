namespace PT;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Load ProfilePage as the main page
        MainPage = new ProfilePage();
    }
}
