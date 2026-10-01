using LL.Core.Model.DataTransferObjects;
using LL.Core.Models.Arguments;
using LL.Core.Models.ViewModels;

namespace LL.Core.Interfaces.Services
{
    public interface ICourseService
    {
        Task<string?> CreateCourse(CourseRequestModel courseRequest, int userId);
        SentenceGroupsResponse? GetSentenceGroups(string courseId, int userId);
        Task<List<CreatedModuleViewModel>?> CreateModules(CreateModulesRequest request, int userId);
    }
}
