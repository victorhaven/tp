using System.Threading.Tasks;

namespace Core.Title
{
    public interface ITitleSceneNavigator
    {
        Task<bool> TryNavigateToTitleAsync();
    }
}
