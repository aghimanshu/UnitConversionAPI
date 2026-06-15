using UnitConversionApi.API.DTOs;

namespace UnitConversionApi.API.Services.Interfaces
{
    public interface IConversionService
    {
        ConversionResponse Convert(ConversionRequest request);
    }
}
