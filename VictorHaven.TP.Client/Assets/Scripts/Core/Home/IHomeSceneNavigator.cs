using System.Threading.Tasks;

namespace Core.Home
{
    public interface IHomeSceneNavigator
    {
        Task<bool> TryNavigateToHomeAsync();
    }
}
