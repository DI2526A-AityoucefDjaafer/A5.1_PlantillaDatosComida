using CommunityToolkit.Mvvm.ComponentModel;

namespace A5._1_PlantillaDatosComida.Models
{
    public partial class Plato:ObservableObject
    {
        [ObservableProperty]
        private string? _nombre;
        [ObservableProperty]
        private string? _imagen;
        [ObservableProperty]
        private string? _tipo;
        [ObservableProperty]
        private bool _gluten;
        [ObservableProperty]
        private bool _soja;
        [ObservableProperty]
        private bool _leche;
        [ObservableProperty]
        private bool _sulfitos;

        public Plato(string nombre, string imagen, string tipo, bool gluten, bool soja, bool leche, bool sulfitos)
        {
            Nombre = nombre;
            Imagen = imagen;
            Tipo = tipo;
            Gluten = gluten;
            Soja = soja;
            Leche = leche;
            Sulfitos = sulfitos;
        }

        public Plato()
        {
        }
    }


}

