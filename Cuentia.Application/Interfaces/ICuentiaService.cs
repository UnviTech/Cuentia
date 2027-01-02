namespace Cuentia.Application.Interfaces;

/// <summary>
/// Operaciones que comparten todos los recursos. Lo que solo tienen algunos va en la interfaz de cada uno.
/// </summary>
/// <typeparam name="TRead">DTO que se devuelve.</typeparam>
/// <typeparam name="TCreate">DTO con los datos para crearlo.</typeparam>
public interface ICuentiaService<TRead, TCreate>
{
    Task<IEnumerable<TRead>> GetAll();
    Task<TRead> GetOne(int ID);
    Task<TRead> Create(TCreate dto);
    Task Delete(int ID);
}

/// <summary>
/// Recurso que también se consulta con sus datos relacionados.
/// </summary>
/// <typeparam name="TRelations">DTO que añade los datos relacionados.</typeparam>
public interface ICuentiaService<TRead, TRelations, TCreate> : ICuentiaService<TRead, TCreate>
{
    Task<TRelations> GetOneWithRelations(int ID);
}
