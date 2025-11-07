using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Superheroes.Services;

namespace A4._3_SempereAndreu_Triggers
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {

        List<Superheroe> heroes { get; set; } = DataService.GetSamples();

        private int indiceActual;

        public int IndiceActual
        {
            get { return indiceActual; }
            set
            {
                indiceActual = value;
                this.NotifyPropertyChanged("IndiceActual");
            }
        }

        private Superheroe heroeActual;
        public Superheroe HeroeActual
        {
            get { return heroeActual; }
            set
            {
                heroeActual = value;
                this.NotifyPropertyChanged("HeroeActual");
            }
        }

        public MainWindow()
        {

            InitializeComponent();
            IndiceActual = 1;
            heroeActual = heroes[indiceActual - 1];

            //Conectamos el grid con el fondo al héroe actual
            GridContenedor.DataContext = heroeActual;

            //Conectamos el textblock del nombre al héroe actual
            NombreTextBlock.DataContext = heroeActual;

            //Conectamos la visibilidad de las imágenes al héroe actual
            ImagenVengador.DataContext = heroeActual;
            ImagenXmen.DataContext = heroeActual;

            //Conectamos la ruta de la imagen a la del héroe actual
            ImagenHeroe.DataContext = heroeActual;

            //Conectamos el índice de la interfaz a nuestro índice del código trasero, al ser un dato y no un objeto, podemos asignar el valor directamente a la propiedad Text
            IndiceInterfaz.Text = indiceActual + "/" + heroes.Count;

        }

        private void SiguienteClick(object sender, RoutedEventArgs e)
        {
            if (indiceActual < heroes.Count)
            {
                indiceActual++;
                heroeActual = heroes[indiceActual - 1];

                //Conectamos el grid con el fondo al héroe actual
                GridContenedor.DataContext = heroeActual;

                //Conectamos el textblock del nombre al héroe actual
                NombreTextBlock.DataContext = heroeActual;

                //Conectamos la visibilidad de las imágenes al héroe actual
                ImagenVengador.DataContext = heroeActual;
                ImagenXmen.DataContext = heroeActual;

                //Conectamos la ruta de la imagen a la del héroe actual
                ImagenHeroe.DataContext = heroeActual;

                //Conectamos el índice de la interfaz a nuestro índice del código trasero, al ser un dato y no un objeto, podemos asignar el valor directamente a la propiedad Text
                IndiceInterfaz.Text = indiceActual + "/" + heroes.Count;
            }
        }

        private void AnteriorClick(object sender, RoutedEventArgs e)
        {
            if (indiceActual > 1)
            {
                indiceActual--;
                heroeActual = heroes[indiceActual - 1];

                //Conectamos el grid con el fondo al héroe actual
                GridContenedor.DataContext = heroeActual;

                //Conectamos el textblock del nombre al héroe actual
                NombreTextBlock.DataContext = heroeActual;

                //Conectamos la visibilidad de las imágenes al héroe actual
                ImagenVengador.DataContext = heroeActual;
                ImagenXmen.DataContext = heroeActual;

                //Conectamos la ruta de la imagen a la del héroe actual
                ImagenHeroe.DataContext = heroeActual;

                //Conectamos el índice de la interfaz a nuestro índice del código trasero, al ser un dato y no un objeto, podemos asignar el valor directamente a la propiedad Text
                IndiceInterfaz.Text = indiceActual + "/" + heroes.Count;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        public void NotifyPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}