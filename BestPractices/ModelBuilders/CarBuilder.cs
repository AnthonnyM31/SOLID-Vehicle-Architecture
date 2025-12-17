using Best_Practices.Models;
using System;

namespace Best_Practices.ModelBuilders
{
    public class CarBuilder
    {
        private string _brand;
        private string _model;
        private string _color;
        private int _year;

        public CarBuilder()
        {
            // Valores iniciales seguros
            _brand = "Generic";
            _model = "Generic";
            _color = "White";
            _year = DateTime.Now.Year; // REQUERIMIENTO: Año Actual Automático
        }

        public CarBuilder SetBrand(string brand)
        {
            _brand = brand;
            return this;
        }

        public CarBuilder SetModel(string model)
        {
            _model = model;
            return this;
        }

        public CarBuilder SetColor(string color)
        {
            _color = color;
            return this;
        }

        public Car Build()
        {
            var car = new Car(_color, _brand, _model);
            car.Year = _year;

            // REQUERIMIENTO: Aplicar las 20 propiedades por defecto
            // Aquí centralizamos la lógica. Si en el futuro cambian, solo tocamos este método.
            ApplyDefaultProperties(car);

            return car;
        }

        private void ApplyDefaultProperties(Vehicle vehicle)
        {
            for (int i = 1; i <= 20; i++)
            {
                vehicle.ExtraProperties.Add($"Property_{i}", $"DefaultValue_{i}");
            }
        }
    }
}