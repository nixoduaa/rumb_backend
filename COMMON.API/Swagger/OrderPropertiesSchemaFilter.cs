using Microsoft.OpenApi.Models;
using Shared.DataTransferObjects;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace COMMON.API.Swagger
{
    /// <summary>
    /// Ordena las propiedades del esquema de Swagger según el atributo [SwaggerOrder].
    /// Las propiedades sin atributo se agregan al final.
    /// </summary>
    public class OrderPropertiesSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (schema.Properties == null || schema.Properties.Count == 0)
            {
                return;
            }

            var propertiesWithOrder = new List<(int Order, string Name, OpenApiSchema Schema)>();
            var propertiesWithoutOrder = new Dictionary<string, OpenApiSchema>();

            var typeProperties = context.Type.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var property in typeProperties)
            {
                if (!schema.Properties.TryGetValue(property.Name, out var propertySchema))
                    continue;

                var orderAttribute = property.GetCustomAttribute<SwaggerOrderAttribute>();
                if (orderAttribute != null)
                    propertiesWithOrder.Add((orderAttribute.Order, property.Name, propertySchema));
                else
                    propertiesWithoutOrder.Add(property.Name, propertySchema);
            }

            // Si alguna propiedad del esquema no se pudo asociar (p. ej. por la política de nombres), no se reordena.
            if (propertiesWithOrder.Count + propertiesWithoutOrder.Count != schema.Properties.Count)
            {
                return;
            }

            schema.Properties.Clear();

            foreach (var item in propertiesWithOrder.OrderBy(x => x.Order))
            {
                schema.Properties.Add(item.Name, item.Schema);
            }

            foreach (var item in propertiesWithoutOrder)
            {
                schema.Properties.Add(item.Key, item.Value);
            }
        }
    }
}
