using System.Collections.ObjectModel;

namespace PT;

public partial class ProfilePage : ContentPage
{
    // Collection to hold photo gallery images
    public ObservableCollection<string> DogPhotos { get; set; }

    // Track expanded state
    private bool isExpanded = false;

    public ProfilePage()
    {
        InitializeComponent();

        // Initialize photo gallery with 9 dog images (3x3 grid)
        DogPhotos = new ObservableCollection<string>
        {
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image1.jpeg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image10.jpg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image2.jpg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image3.jpg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image4.png",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image5.jpeg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image6.jpeg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image7.jpeg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image8.jpg",
            "C:\\Users\\User\\source\\repos\\PT\\Images Group 2\\image9.jpg"
        };

        // Bind CollectionView
        PhotoGallery.ItemsSource = DogPhotos;

        // Initial "collapsed" state
        BioExpander.IsExpanded = false;
        BioLabel.IsVisible = true;
        ReadMoreLabel.Text = "Read More";
    }

    // Handle Read More / Read Less toggle
    private void OnReadMoreTapped(object sender, EventArgs e)
    {
        if (!isExpanded)
        {
            // Expand
            BioExpander.IsExpanded = true;
            BioLabel.IsVisible = false;
            ReadMoreLabel.Text = "Read Less";
            isExpanded = true;
        }
        else
        {
            // Collapse
            BioExpander.IsExpanded = false;
            BioLabel.IsVisible = true;
            ReadMoreLabel.Text = "Read More";
            isExpanded = false;
        }
    }
}
