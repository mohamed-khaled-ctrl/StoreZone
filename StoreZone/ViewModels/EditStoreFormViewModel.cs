using StoreZone.Attributes;

namespace StoreZone.ViewModels
{
    public class EditStoreFormViewModel : StoreFormViewModel
    {
        public int Id { get; set; }

        public string CurrentImage { get; set; } = string.Empty;
    }
}
