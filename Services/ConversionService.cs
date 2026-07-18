using Microsoft.Extensions.Logging;
using UnitConversionAPI.Models;

namespace UnitConversionAPI.Services
{
    public class ConversionService : IConversionService
    {
        private readonly ILogger<ConversionService> _logger;

        public ConversionService(ILogger<ConversionService> logger)
        {
            _logger = logger;
        }

        public ConversionResponse Convert(ConversionRequest request)
        {
            _logger.LogInformation(
                "Request received: Value={Value}, From={From}, To={To}",
                request.Value,
                request.FromUnit,
                request.ToUnit);

            try
            {
                if (request == null)
                {
                    _logger.LogError("Request object is null.");
                    throw new ArgumentNullException(nameof(request), "Request cannot be null.");
                }

                string from = request.FromUnit.Trim().ToLower();
                string to = request.ToUnit.Trim().ToLower();

                // Validate same units
                if (from == to)
                {
                    _logger.LogError("Source and destination units are the same.");
                    throw new ArgumentException("Both units cannot be the same.");
                }

                double result;

                switch ((from, to))
                {               

                    case ("meter", "feet"):
                        result = request.Value * 3.28084;
                        break;

                    case ("feet", "meter"):
                        result = request.Value / 3.28084;
                        break;

                    case ("kilometer", "mile"):
                        result = request.Value * 0.621371;
                        break;

                    case ("mile", "kilometer"):
                        result = request.Value / 0.621371;
                        break;

                    case ("kilogram", "pound"):
                        result = request.Value * 2.20462;
                        break;

                    case ("pound", "kilogram"):
                        result = request.Value / 2.20462;
                        break;

                    case ("gram", "kilogram"):
                        result = request.Value / 1000;
                        break;

                    case ("kilogram", "gram"):
                        result = request.Value * 1000;
                        break;


                    case ("celsius", "fahrenheit"):
                        result = (request.Value * 9 / 5) + 32;
                        break;

                    case ("fahrenheit", "celsius"):
                        result = (request.Value - 32) * 5 / 9;
                        break;

                    case ("celsius", "kelvin"):
                        result = request.Value + 273.15;
                        break;

                    case ("kelvin", "celsius"):
                        result = request.Value - 273.15;
                        break;

                    default:

                        _logger.LogError(
                            "Unsupported conversion requested. From={From}, To={To}",
                            from,
                            to);

                        throw new ArgumentException(
                            $"Conversion from '{request.FromUnit}' to '{request.ToUnit}' is not supported.");
                }

                _logger.LogInformation(
                    "Conversion successful. Result={Result}",
                    result);

                return new ConversionResponse
                {
                    OriginalValue = request.Value,
                    FromUnit = request.FromUnit,
                    ToUnit = request.ToUnit,
                    ConvertedValue = Math.Round(result, 4)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Conversion failed.");

                throw;
            }
        }
    }
}