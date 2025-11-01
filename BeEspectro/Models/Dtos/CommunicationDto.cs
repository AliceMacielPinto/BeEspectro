namespace BeEspectro.Models.Dtos
{
    public class CommunicationDto
    {
        public class CategoryDto
        {
            public string Name { get; set; }
            public string IconUrl { get; set; }
        }

        public class PictogramDto
        {
            public string Name { get; set; }
            public string ImageUrl { get; set; }
            public string VoiceUrl { get; set; }
            public int CategoryId { get; set; }
        }

        public class MessageDto
        {
            public int UserProfileId { get; set; }
            public List<int> PictogramIds { get; set; }
            public string Text { get; set; }
        }

        public class FavoriteItemDto
        {
            public int UserId { get; set; }
            public List<int> PictogramIds { get; set; }
            public string Text { get; set; }
        }


    }
}
