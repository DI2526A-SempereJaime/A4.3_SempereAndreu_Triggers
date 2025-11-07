using System.ComponentModel;

public class Superheroe : INotifyPropertyChanged
{
    //propiedades no autoimplementadas ya que debemos definir en el setter una llamada al método NotifyPropertyChanged
    private string nombre;
    public string Nombre
    {
        get { return this.nombre; }
        set
        {
            nombre = value;
            this.NotifyPropertyChanged("Nombre");
        }
    }

    private string imagenRuta;
    public string ImagenRuta
    {
        get { return imagenRuta; }
        set
        {
            imagenRuta = value;
            this.NotifyPropertyChanged("ImagenRuta");
        }
    }

    private bool vengador;
    public bool Vengador
    {
        get { return vengador; }
        set
        {
            vengador = value;
            this.NotifyPropertyChanged("Vengador");
        }
    }

    private bool xmen;
    public bool Xmen
    {
        get { return xmen; }
        set
        {
            xmen = value;
            this.NotifyPropertyChanged("Xmen");
        }
    }

    private bool heroe;
    public bool Heroe
    {
        get { return heroe; }
        set
        {
            heroe = value;
            this.NotifyPropertyChanged("Heroe");
        }
    }

    public Superheroe()
    {
    }

    public Superheroe(string nombre, string imagenRuta, bool vengador, bool xmen, bool heroe)
    {
        Nombre = nombre;
        ImagenRuta = imagenRuta;
        Vengador = vengador;
        Xmen = xmen;
        Heroe = heroe;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public void NotifyPropertyChanged(string propertyName)
    {
        this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

}