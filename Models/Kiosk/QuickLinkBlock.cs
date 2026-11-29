namespace DubaiAirports.Cms.Models.Kiosk;

[ContentType(DisplayName = "Quick Link", GUID = "6b1f2c3d-1111-4000-8000-000000000001")]
public class QuickLinkBlock : BlockData
{
    [Display(Name = "Title", Order = 10)]
    public virtual string Title { get; set; }
}