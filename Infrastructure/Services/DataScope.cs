using Application.Interfaces.Common;

namespace Infrastructure.Services;

public sealed class DataScope : IDataScope
{
    public bool BypassFilters { get; private set; } = true;
    public int[] VisibleUnitIds { get; private set; } = Array.Empty<int>();
    public int[] DirectUnitIds { get; private set; } = Array.Empty<int>();

    public void Set(bool bypass, IEnumerable<int> visibleUnitIds, IEnumerable<int> directUnitIds)
    {
        BypassFilters = bypass;
        VisibleUnitIds = visibleUnitIds.Distinct().ToArray();
        DirectUnitIds = directUnitIds.Distinct().ToArray();
    }
}
