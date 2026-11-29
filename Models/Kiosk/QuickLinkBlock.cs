namespace DubaiAirports.Cms.Models.Kiosk;

[ContentType(DisplayName = "Quick Link", GUID = "6b1f2c3d-1111-4000-8000-000000000001")]
public class QuickLinkBlock : BlockData
{
    [Display(Name = "Title", Description = "Enter the title for the quick link",order = 10)]
    public virtual string Title { get; set; }
    [Display(Name = "Icon", Order = 20)]
    public virtual string Icon { get; set; }

        [Display(Name = "Link URL", Order = 20)]
    public virtual string Url { get; set; }

}
