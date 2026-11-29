using Service.Contracts.Borradores;
using Service.Contracts.Consulados;
using Service.Contracts.Devoluciones;
using Service.Contracts.Personas;
using Service.Contracts.Solicitudes;
using Service.Contracts.Valoracion;

namespace Service.Contracts
{
    /// <summary>
    /// Punto único de acceso a los servicios de negocio de Mujeres Buscadoras.
    /// Los controladores solo dependen de esta interfaz.
    /// </summary>
    public interface IServiceMujeresBuscadorasManager
    {
        ISolicitudService SolicitudService { get; }
        ITransmisionService TransmisionService { get; }
        IBorradorService BorradorService { get; }
        IPersonaService PersonaService { get; }
        IConsuladoService ConsuladoService { get; }
        IValoracionService ValoracionService { get; }
        IDevolucionService DevolucionService { get; }
    }
}
