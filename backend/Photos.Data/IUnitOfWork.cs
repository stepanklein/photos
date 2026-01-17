namespace Photos.Data;

public interface IUnitOfWork
{

    Task Commit();

}
