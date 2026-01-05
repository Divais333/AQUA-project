namespace NeptuneEvo.Players.Popup.List.Models
{
    public class ListDataWithImage : ListData
    {
        public string ImageUrl { get; set; }

        public ListDataWithImage(string name, object id, string imageUrl) : base(name, id)
        {
            this.ImageUrl = imageUrl;
        }
    }
}