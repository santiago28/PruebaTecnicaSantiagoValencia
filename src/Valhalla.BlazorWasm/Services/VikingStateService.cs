using Valhalla.BlazorWasm.Models;

namespace Valhalla.BlazorWasm.Services;

public class VikingStateService
{
    private List<VikingDto> _vikings = [];

    public IReadOnlyList<VikingDto> Vikings => _vikings.AsReadOnly();

    public event Action? OnChange;

    public void SetVikings(IEnumerable<VikingDto> vikings)
    {
        _vikings = [.. vikings];
        NotifyStateChanged();
    }

    public void AddOrUpdateViking(VikingDto viking)
    {
        var existing = _vikings.FindIndex(v => v.Id == viking.Id);
        if (existing >= 0)
            _vikings[existing] = viking;
        else
            _vikings.Add(viking);

        NotifyStateChanged();
    }

    public void RemoveViking(Guid id)
    {
        _vikings.RemoveAll(v => v.Id == id);
        NotifyStateChanged();
    }

    private void NotifyStateChanged() => OnChange?.Invoke();
}
