using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;

namespace Repository.MujeresBuscadoras
{
    internal class RolPersonaSolicitudRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<RolPersonaSolicitud>(repositoryContext), IRolPersonaSolicitudRepository
    {
        public void CreateRolPersonaSolicitud(RolPersonaSolicitud rol) => Create(rol);
    }
}
