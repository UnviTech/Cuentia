using AutoMapper;

using Cuentia.Application.Interfaces;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models.Common;
using Cuentia.Infrastructure;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cuentia.Application.Services;

/// <summary>
/// Lo que comparten los catálogos. Cada uno indica sus textos y qué no se puede repetir.
/// </summary>
public abstract class CatalogService<TModel, TRead, TRelations, TCreate> : ICuentiaService<TRead, TRelations, TCreate>
    where TModel : CatalogModel
{
    #region Fields & Dependencies
    protected readonly CuentiaDbContext _context;
    private readonly IMapper _mapper;
    private readonly ICurrentUserService _currentUser;
    private readonly ILogger _logger;
    #endregion

    #region Constructors
    protected CatalogService(CuentiaDbContext context, IMapper mapper, ICurrentUserService currentUser, ILogger logger)
    {
        _context = context;
        _mapper = mapper;
        _currentUser = currentUser;
        _logger = logger;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Lo que se dice al usuario si no existe.
    /// </summary>
    protected abstract string NotFoundText { get; }
    #endregion

    #region Public Methods
    public async Task<IEnumerable<TRead>> GetAll()
        => _mapper.Map<IEnumerable<TRead>>(await _context.Set<TModel>().AsNoTracking().ToListAsync());

    public async Task<TRelations> GetOneWithRelations(int ID)
        // el catálogo es de todos, pero los gastos no: solo van los propios
        => _mapper.Map<TRelations>(await Find(_context.Set<TModel>()
            .Include(x => x.Expenses.Where(e => e.UserID == _currentUser.ID)).ThenInclude(e => e.Shares)
            .AsNoTracking(), ID));

    public async Task<TRead> GetOne(int ID) => _mapper.Map<TRead>(await Find(_context.Set<TModel>().AsNoTracking(), ID));

    public async Task<TRead> Create(TCreate dto)
    {
        await EnsureUnique(dto);

        var model = _mapper.Map<TModel>(dto);

        _context.Set<TModel>().Add(model);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created {Catalog} with ID {Id}", typeof(TModel).Name, model.ID);

        return _mapper.Map<TRead>(model);
    }

    public async Task Delete(int ID)
    {
        _context.Set<TModel>().Remove(await Find(_context.Set<TModel>(), ID));
        await _context.SaveChangesAsync();

        _logger.LogInformation("Deleted {Catalog} with ID {Id}", typeof(TModel).Name, ID);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Lanza una excepción si ya hay uno igual.
    /// </summary>
    protected abstract Task EnsureUnique(TCreate dto);

    private async Task<TModel> Find(IQueryable<TModel> query, int ID)
        => await query.FirstOrDefaultAsync(x => x.ID == ID)
            ?? throw new NotFoundException($"{typeof(TModel).Name} with ID {ID} not found.", NotFoundText);
    #endregion
}
