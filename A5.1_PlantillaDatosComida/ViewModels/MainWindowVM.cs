using A5._1_PlantillaDatosComida.Models;
using A5._1_PlantillaDatosComida.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace A5._1_PlantillaDatosComida.ViewModels
{
    public partial class MainWindowVM : ObservableObject
    {
        

        [ObservableProperty]
        private ObservableCollection<Plato>? _lPlatos;

        [ObservableProperty]
        private ObservableCollection<string>? _lTipos;

        [ObservableProperty]
        private Plato? _platoSeleccionado;

        public MainWindowVM()
        {
            LPlatos = Services.DataService.GetSamples();
            LTipos = Services.DataService.GetTipos();
            LimpiarSeleccion();
        }

        [RelayCommand]
        public void LimpiarSeleccion()
        {
            PlatoSeleccionado = null;
        }
    }
}
