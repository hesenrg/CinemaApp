using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL;

public class RepositoryFactory
{
    private readonly StorageType _storageType;

    public RepositoryFactory(StorageType storageType)
    {
        _storageType = storageType;
    }

    public IMovieRepository CreateMovieRepository()
    {
        return _storageType == StorageType.File
            ? new FileMovieRepository()
            : new InMemoryMovieRepository();
    }

    public ISessionRepository CreateSessionRepository()
    {
        return _storageType == StorageType.File
            ? new FileSessionRepository()
            : new InMemorySessionRepository();
    }

    public ITicketRepository CreateTicketRepository()
    {
        return _storageType == StorageType.File
            ? new FileTicketRepository()
            : new InMemoryTicketRepository();
    }
}
