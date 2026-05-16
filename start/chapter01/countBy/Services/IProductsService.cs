using CountBy.Models;
using System.Threading.Tasks;
namespace CountBy.Services;

public interface IProductsService 
{
    Task<IReadOnlyCollection<CategoryDTO>> GetCategoryInfoAsync();
}