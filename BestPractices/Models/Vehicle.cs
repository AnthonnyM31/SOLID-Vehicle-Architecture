using System;
using System.Collections.Generic;

namespace Best_Practices.Models
{
    public abstract class Vehicle : IVehicle
    {
        #region Private properties
        private bool _isEngineOn { get; set; }
        #endregion

        #region Properties
        public readonly Guid ID;
        public virtual int Tires { get; set; }
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double Gas { get; set; }
        public double FuelLimit { get; set; }
        
        // REQUERIMIENTO: Año actual
        public int Year { get; set; } 

        // REQUERIMIENTO: 20 Propiedades por defecto
        // Usamos un Diccionario para manejar las propiedades extra sin llenar la clase de basura
        public Dictionary<string, string> ExtraProperties { get; set; } 
        #endregion

        #region Constructors
        // Eliminamos la lógica compleja del constructor para delegarla al Builder
        public Vehicle(string color, string brand, string model, double fuelLimit = 10)
        {
            ID = Guid.NewGuid();
            Color = color;
            Brand = brand;
            Model = model;
            FuelLimit = fuelLimit;
            ExtraProperties = new Dictionary<string, string>();
        }
        #endregion

        #region Methods
        // (Mantener los métodos existentes AddGas, StartEngine, etc. tal cual estaban)
        public void AddGas()
        {
            if(Gas <= FuelLimit) { Gas += 0.1; }
            else { throw new Exception("Gas Full"); }
        }

        public void StartEngine()
        {
            if (_isEngineOn) throw new Exception("Engine is already on");
            if (NeedsGas()) throw new Exception("No enough gas. You need to go to Gas Station");
            _isEngineOn = true;
        }

        public bool NeedsGas() => !(Gas > 0);
        public bool IsEngineOn() => _isEngineOn;

        public void StopEngine()
        {
            if (!_isEngineOn) throw new Exception("Engine already stopped");
            _isEngineOn = false;
        }
        #endregion
    }
}