namespace Shared.DataTransferObjects
{
    /// <summary>
    /// Define el orden en que una propiedad aparece en el esquema de Swagger (ver OrderPropertiesSchemaFilter).
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class SwaggerOrderAttribute : Attribute
    {
        public int Order { get; private set; }

        public SwaggerOrderAttribute(int order)
        {
            Order = order;
        }
    }
}
