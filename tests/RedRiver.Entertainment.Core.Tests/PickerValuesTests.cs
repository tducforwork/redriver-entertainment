using RedRiver.Entertainment.Core.Content;

namespace RedRiver.Entertainment.Core.Tests;

public class PickerValuesTests
{
    [Fact]
    public void Dropdown_value_is_read_from_json_array()
    {
        Assert.Equal("Liên kết ngoài", PickerValues.DropdownSingle("[\"Liên kết ngoài\"]"));
        Assert.Null(PickerValues.DropdownSingle("[]"));
        Assert.Null(PickerValues.DropdownSingle(null));
    }

    [Fact]
    public void Document_picker_value_ignores_junk()
    {
        var id = Guid.NewGuid();
        Assert.Equal([id], PickerValues.Documents($"umb://document/{id:N},rac,"));
        Assert.Empty(PickerValues.Documents(null));
    }
}
