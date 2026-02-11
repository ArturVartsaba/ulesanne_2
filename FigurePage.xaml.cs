using Microsoft.Maui.Controls.Shapes;

namespace ulesanne_2;

public partial class FigurePage : ContentPage
{
    BoxView boxView;
    Ellipse pall;
    Polygon kolmnurk;
    Random rnd = new Random();
    HorizontalStackLayout hsl;
    List<string> nupud = new List<string>() { "Tagasi", "Avaleht", "Edasi" };
    VerticalStackLayout vsl;
    public FigurePage()
    {
        //BoxView kasutamine
        int r = rnd.Next(256);
        int g = rnd.Next(256);
        int b = rnd.Next(256);
        boxView = new BoxView
        { 
            Color = Color.FromRgb(r, g, b),
            WidthRequest = 200,
            HeightRequest = 200,
            HorizontalOptions = LayoutOptions.Center,
            Background=Color.FromRgba(0,0,0,0), // Teeb ta läbipaistvaks, et saaks ta peale teksti panna
            CornerRadius = 30,
        };
        TapGestureRecognizer tap = new TapGestureRecognizer();
        boxView.GestureRecognizers.Add(tap);
        tap.Tapped += (sender, e) => 
        {
            int r = rnd.Next(256);
            int g = rnd.Next(256);
            int b = rnd.Next(256);
            boxView.Color = Color.FromRgb(r, g, b);
            boxView.WidthRequest = boxView.Width + 20;
            boxView.HeightRequest = boxView.Height + 30;
            if(boxView.WidthRequest>(int)DeviceDisplay.MainDisplayInfo.Width/3)
            {
                boxView.WidthRequest = 200;
                boxView.HeightRequest = 200;
            }
        };
        //Ellipse kasutamine
        pall = new Ellipse 
        { 
            WidthRequest= 200,
            HeightRequest = 200,
            Fill=new SolidColorBrush(Color.FromRgb(b,g,r)), // Kujundi värv brush'i abil
            Stroke=Colors.BurlyWood, // Äärise värv
            StrokeThickness = 5, //Äärise paksus
            HorizontalOptions = LayoutOptions.Center
        };
    }
}