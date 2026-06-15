using UnitConversionApi.API.Data;
using UnitConversionApi.API.DTOs;
using UnitConversionApi.API.Services.Interfaces;

namespace UnitConversionApi.API.Services
{
    public class ConversionService : IConversionService
    {
        public ConversionResponse Convert(ConversionRequest request)
        {
            var fromUnit = UnitRepository.Units
                .FirstOrDefault(x =>
                    x.Name.Equals(request.FromUnit,
                    StringComparison.OrdinalIgnoreCase));

            var toUnit = UnitRepository.Units
                .FirstOrDefault(x =>
                    x.Name.Equals(request.ToUnit,
                    StringComparison.OrdinalIgnoreCase));

            if (fromUnit is null || toUnit is null)
                throw new Exception("Invalid Unit");

            if (fromUnit.Category != toUnit.Category)
                throw new Exception("Unit categories mismatch");

            double convertedValue;

            if (fromUnit.Category.ToString() == "Temperature")
            {
                convertedValue = ConvertTemperature(
                    request.Value,
                    request.FromUnit,
                    request.ToUnit);
            }
            else
            {
                var baseValue =
                    request.Value * fromUnit.FactorToBase;

                convertedValue =
                    baseValue / toUnit.FactorToBase;
            }

            return new ConversionResponse
            {
                OriginalValue = request.Value,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit,
                ConvertedValue = Math.Round(convertedValue, 4)
            };
        }

        private double ConvertTemperature(
            double value,
            string from,
            string to)
        {
            if (from == "celsius" && to == "fahrenheit")
                return value * 9 / 5 + 32;

            if (from == "fahrenheit" && to == "celsius")
                return (value - 32) * 5 / 9;

            return value;
        }
    }
}
