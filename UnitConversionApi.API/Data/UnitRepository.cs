using UnitConversionApi.API.Models;

namespace UnitConversionApi.API.Data
{
    public static class UnitRepository
    {
        public static readonly List<UnitDefinition> Units =
        [
            new()
        {
            Name = "meter",
            Category = UnitCategory.Length,
            FactorToBase = 1
        },

        new()
        {
            Name = "foot",
            Category = UnitCategory.Length,
            FactorToBase = 0.3048
        },

        new()
        {
            Name = "kilogram",
            Category = UnitCategory.Weight,
            FactorToBase = 1
        },

        new()
        {
            Name = "pound",
            Category = UnitCategory.Weight,
            FactorToBase = 0.453592
        },
        new()
        {
            Name = "celsius",
            Category = UnitCategory.Temperature,
            FactorToBase = 1
        },

        new()
        {
            Name = "fahrenheit",
            Category = UnitCategory.Temperature,
            FactorToBase = 1
        }
        ];
    }
}
