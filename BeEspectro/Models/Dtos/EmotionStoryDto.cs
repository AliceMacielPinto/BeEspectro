namespace BeEspectro.Models.Dtos
{
    public class EmotionStoryDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string UserCreation { get; set; }
        public List<EmotionSceneDto> EmotionScenes { get; set; }
    }

    public class EmotionSceneDto
    {
        public int Id { get; set; }
        public string SceneText { get; set; }
        public string SceneImage { get; set; }
        public List<EmotionChoiceDto> EmotionChoices { get; set; }
    }

    public class EmotionChoiceDto
    {
        public int Id { get; set; }
        public string ChoiceText { get; set; }
        public string ChoiceImage { get; set; }
        public string ResultType { get; set; }
        public int? NextSceneId { get; set; }

        // 👇 campo temporário que o front usa pra indicar a próxima cena por índice
        public int? NextSceneIndex { get; set; }
    }
}
