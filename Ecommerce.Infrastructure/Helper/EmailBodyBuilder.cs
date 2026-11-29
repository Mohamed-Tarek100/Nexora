using Ecommerce.Application.Common.Interfaces;
using System.Reflection;

namespace Ecommerce.Infrastructure.Helper
{
    public class EmailBodyBuilder : IEmailBodyBuilder
    {
        public string GenerateEmailBody(
            string template,
            Dictionary<string, string> templateModel)
        {
            var assembly = typeof(EmailBodyBuilder).Assembly;

            // Get all embedded resources
            var resources = assembly.GetManifestResourceNames();

            var resourceName =
                $"Ecommerce.Infrastructure.Templetes.{template}.html";

            using var stream =
                assembly.GetManifestResourceStream(resourceName);

            if (stream is null)
            {
                throw new FileNotFoundException(
                    $"Resource not found: {resourceName}");
            }

            using var reader = new StreamReader(stream);

            var body = reader.ReadToEnd();

            foreach (var item in templateModel)
            {
                body = body.Replace(item.Key, item.Value);
            }

            return body;
        }
    }
}