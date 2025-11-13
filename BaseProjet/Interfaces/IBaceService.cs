using BaseProjet.Models;
namespace BaseProjet.Interfaces
{
    public interface IBaceService<T>
    {
       void Add(T item);
       List<T> GetAll();

    }
      
    
}
