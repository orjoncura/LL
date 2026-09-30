using LL.Core.Models.ViewModels;

namespace LL.Core.Model.DataTransferObjects;

public class SentenceGroupsResponse
{
    public CreatedModuleViewModel? KeyWords { get; set; }
    public List<SentenceGroupResult> Groups { get; set; } = [];
}
