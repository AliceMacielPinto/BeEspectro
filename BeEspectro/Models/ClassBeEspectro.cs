using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Collections.Generic;
using System.Security.Policy;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Globalization;
using static BeEspectro.Models.ClassBeEspectro;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.PortableExecutable;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;

namespace BeEspectro.Models
{
    public class ClassBeEspectro
    {
        public class User
        {
            public int UserId { get; set; }
            public string Name { get; set; }
            public string LastName { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string CPF { get; set; }
            public string PhoneNumber { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Photo { get; set; }
            public string LegalGuardian { get; set; }
            public string LoginUser { get; set; }
            public string Password { get; set; }
            public int TypeOfUser { get; set; }
            public int AuthorizesDataSharing { get; set; }
            public string Specialty { get; set; }
            public string Color {  get; set; }
            public string ModulesEnabled { get; set; }
            public DateTime? AuthotizationDate { get; set; }
            public DateTime? DateCreation { get; set; }
            public User()
            {
                UserId = 0;
                Name = "";
                LastName = "";
                DateOfBirth = null;
                CPF = "";
                PhoneNumber = "";
                Phone = "";
                Email = "";
                Photo = "";
                LegalGuardian = "";
                LoginUser = "";
                Password = "";
                TypeOfUser = 0;
                AuthorizesDataSharing = 0;
                Specialty = "";
                Color = "";
                ModulesEnabled = "";
                AuthotizationDate = null;
                DateCreation = null;
            }
        }

        // Classe para erro 
        public class Erro
        {
            public int Codigo { get; set; }
            public string Mensagem { get; set; }
            public string Detalhes { get; set; }
            public string Contexto { get; set; }

            public Erro(int codigo, string mensagem, string detalhes, string contexto)
            {
                Codigo = codigo;
                Mensagem = mensagem;
                Detalhes = detalhes;
                Contexto = contexto;
            }
        }
        public class UserLoginRequest
        {
            public string LoginUser { get; set; }
            public string Password { get; set; }
        }

        public class MyCircle
        {
            public int Id { get; set; }
            public string UserEmail { get; set; } // usuario dono do circulo
            public string Email { get; set; }
            public string Name { get; set; }
            public string NickName { get; set; }
            public string Photo { get; set; }
            [MaxLength(40)]
            public string? Phone { get; set; }
            public DateTime? DateCreation { get; set; }
            public MyCircle()
            {
                Id = 0;
                UserEmail = "";
                Name = "";               
                Email = "";
                Photo = "";
                NickName = "";
                Phone = "";
                DateCreation = null;
            }
        }

        public class Searchs
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string SubTitle { get; set; }
            public string Description { get; set; }
            public string Author {  get; set; }
            public string UserCreation {  get; set; }
            public string File {  get; set; }
            public string Status { get; set; }
            public string TypeOfFile { get; set; }
            public string Link {  get; set; }
            public string? EvaluationComment { get; set; }
            public string DateCreation { get; set; }

            public Searchs()
            {
                Id = 0;
                Title = "";
                SubTitle = "";
                Description = "";
                Author = "";
                UserCreation = "";
                File = "";
                Status = "";
                TypeOfFile = "";
                Link = "";
                EvaluationComment = "";
                DateCreation = "";
            }
        }
        public class StatusChangeNotificationRequest
        {
            public string Email { get; set; }       // Email do UserCreation
            public string SearchTitle { get; set; } // Título da pesquisa
            public string NewStatus { get; set; }   // Novo status
        }
        public class Events
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Organizer { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public string Localization { get; set; }
            public string ExtraInfos { get; set; }
            public string TypeOfFile { get; set; }
            public string File { get; set; }
            public string UserCreation { get; set; }
            public string DateCreation { get; set; }

            public Events()
            {
                Id = 0;
                Title = "";
                Description = "";
                Organizer = "";
                StartDate = "";
                EndDate = "";
                Localization = "";
                ExtraInfos = "";
                TypeOfFile = "";
                File = "";
                UserCreation = "";
                DateCreation = "";
            }
        }

        public class Informative
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string SubTitle { get; set; }
            public string Description { get; set; }
            public string Author { get; set; }
            public string UserCreation { get; set; }
            public string File { get; set; }
            public string Status { get; set; }
            public string TypeOfFile { get; set; }
            public string Link { get; set; }
            public string? EvaluationComment { get; set; }
            public string DateCreation { get; set; }

            public Informative()
            {
                Id = 0;
                Title = "";
                SubTitle = "";
                Description = "";
                Author = "";
                UserCreation = "";
                File = "";
                Status = "";
                TypeOfFile = "";
                Link = "";
                EvaluationComment = "";
                DateCreation = "";
            }
        }
        
        public class Noticia
        {
            public int Id { get; set; }
            public string Titulo { get; set; }
            public string Descricao { get; set; }
            public string Autor { get; set; }
            public DateTime Data { get; set; }
            public string? Link { get; set; }
            public string? ImagemUrl { get; set; }
            // Status da moderação (Pendente, Aprovada, Rejeitada)
            public string Status { get; set; } = "Pendente";
            // Campos de auditoria
            public string? Moderador { get; set; }
            public DateTime? DataModeracao { get; set; }
            public string? MotivoRejeicao { get; set; }
            public Noticia()
            {
                Id = 0;
                Titulo = "";
                Descricao = "";
                Autor = "";
                Data = DateTime.Now;
                Link = "";
                ImagemUrl = "";
                Status = "";
                Moderador = "";
                DataModeracao = null;
                MotivoRejeicao = "";
            }
        }

        public class Treatment
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public string File { get; set; }
            public string TypeOfFile { get; set; }
            public string ExtraInfos { get; set; }
            public string Image { get; set; }
            public string DateCreation {  get; set; }
            public string UserCreation {  get; set; }
            public Treatment()
            {
                Id = 0;
                Title = "";
                Description = "";
                StartDate = "";
                EndDate = "";
                File = "";
                TypeOfFile = "";
                ExtraInfos = "";
                Image = "";
                DateCreation = "";
                UserCreation = "";
            }
        }

        public class EventCalendar
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Localization { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public string Observation { get; set; }
            public string AlertMinutes { get; set; }
            public string? Color { get; set; }
            public string? Participant { get; set; }
            public string DateCreation { get; set; }
            public string UserCreation { get; set; }
            public EventCalendar()
            {
                Id = 0;
                Title = "";
                Localization = "";
                StartDate = "";
                EndDate = "";
                Observation = "";
                AlertMinutes = "";
                Color = "";
                Participant = "";
                DateCreation = "";
                UserCreation = "";
            }
        }
        public class RoutineActivity
        {
            public string Name { get; set; }
            public int Duration { get; set; }

            public RoutineActivity()
            {
                Name = "";
                Duration = 0;
            }
        }
        public class Routine
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string UserEmail { get; set; }
            public string StartDate { get; set; }
            public string EndDate { get; set; }
            public string Category { get; set; }
            public string Location { get; set; }
            public string DateCreation { get; set; }
            public List<RoutineActivity> Activities { get; set; }

            public Routine()
            {
                Id = 0;
                Title = "";
                Description = "";
                UserEmail = "";
                StartDate = "";
                EndDate = "";
                Category = "";
                Location = "";
                DateCreation = DateTime.Now.ToString("dd/MM/yyyy");
                Activities = new List<RoutineActivity>();
            }
        }

        public class Reminders
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Date { get; set; }
            public string Time { get; set; }
            public int Active {  get; set; }
            public string DateCreation { get; set; }
            public string UserCreation { get; set; }

            public Reminders()
            {
                Id = 0;
                Title = "";
                Description = "";
                Date = "";
                Time = "";
                Active = 0;
                UserCreation = "";
                DateCreation = DateTime.Now.ToString("dd/MM/yyyy");
            }
        }

        public class Doctors
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string CRM { get; set; }
            public string Specialty { get; set; }
            public string City { get; set; }
            public string Address { get; set; }
            public int YearsExperience { get; set; }
            public string Phone { get; set; }
            public string PhotoUrl { get; set; }
            public string Education { get; set; }
            public string Approach {  get; set; }
            public string DateCreation { get; set; }

            // Status do médico (pendente, aprovado, rejeitado)
            public string Status { get; set; }

            // Relacionamento: um médico tem várias consultas
            public List<Consultas> Consultas { get; set; } = new List<Consultas>();
            public ICollection<ProfessionalReview> Reviews { get; set; }

            public Doctors()
            {
                Id = 0;
                Name = "";
                Email = "";
                CRM = "";
                Specialty = "";
                City = "";
                Address = "";
                YearsExperience = 0;
                Phone = "";
                PhotoUrl = "";
                Education = "";
                Approach = "";
                DateCreation = "";
                Status = "";
                Consultas = new List<Consultas>();
                Reviews = new List<ProfessionalReview>();
            }
        }

        public class ProfessionalReview
        {
            public int ReviewId { get; set; }

            public int ProfessionalId { get; set; }

            [JsonIgnore] // evita loop na hora de serializar 
            public Doctors? Professional { get; set; }

            public int UserId { get; set; }

            public User? User { get; set; }

            public int Rating { get; set; }

            public string? Comment { get; set; }
            public string? NameReview {  get; set; }

            public DateTime DateCreated { get; set; } = DateTime.Now;
        }

        public class Consultas
        {
            public int Id { get; set; }
            public int MedicoId { get; set; }
            public int UserId { get; set; }
            public string PacienteNome { get; set; }
            public string DataHora { get; set; }
            public string Local { get; set; }
            public string Observacao { get; set; }

            // Status da consulta
            public string Status { get; set; } // Aguardando Aprovação, Agendada, Concluída, Cancelada

            public Consultas()
            {
                Id = 0;
                MedicoId = 0;
                UserId = 0;
                PacienteNome = "";
                DataHora = "";
                Local = "";
                Observacao = "";
                Status = "Aguardando Aprovação";
            }
        }

        public class Exams
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string Observation { get; set; }
            public string ResponsibleDoctor { get; set; }
            public string UserCreation { get; set; }
            public string File { get; set; }
            public string TypeOfFile { get; set; }
            public string Link { get; set; }
            public string DateCreation { get; set; }

            public Exams()
            {
                Id = 0;
                Title = "";
                Description = "";
                Observation = "";
                ResponsibleDoctor = "";
                UserCreation = "";
                File = "";
                TypeOfFile = "";
                Link = "";
                DateCreation = "";
            }
        }

        public class Medicines
        {
            public int Id { get; set; }
            public string PatientName { get; set; }
            public string PatientEmail { get; set; }
            public string MedicineName { get; set; }
            public string Description { get; set; }
            public string ResponsibleDoctor { get; set; }
            public string UserCreation { get; set; }
            public string Dosage { get; set; }
            public string PatientWeight { get; set; }
            public string RecommendedDose { get; set; }
            public string DateCreation { get; set; }

            public Medicines()
            {
                Id = 0;
                PatientName = "";
                PatientEmail = "";
                MedicineName = "";
                Description = "";
                ResponsibleDoctor = "";
                UserCreation = "";
                Dosage = "";
                PatientWeight = "";
                RecommendedDose = "";
                DateCreation = "";
            }
        }

        public class Notes
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string UserCreation { get; set; }
            public string DateCreation { get; set; }

            public Notes()
            {
                Id = 0;
                Title = "";
                Description = "";
                UserCreation = "";
                DateCreation = "";
            }
        }

        public class Welcomes
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string Description { get; set; }
            public string ContentType { get; set; }

            public string? Url { get; set; }
            public string? File { get; set; }
            public string? ButtonText { get; set; }
            public string? ButtonAction { get; set; }
            public string? AltText { get; set; }
            public string? Transcript { get; set; }
            public string? Tags { get; set; }
            public string UserCreation { get; set; }
            public string DateCreation { get; set; }
            public Welcomes()
            {
                Id = 0;
                Title = "";
                Description = "";
                ContentType = "Text";
                Url = "";
                File = "";
                ButtonText = "";
                ButtonAction = "";
                AltText = "";
                Transcript = "";
                Tags = "";
                UserCreation = "";
                DateCreation = DateTime.Now.ToString("dd/MM/yyyy HH: mm"); 
            }
        }

        public class Emotions
        {
            public int Id { get; set; }
            public string Title { get; set; }
            public string EmotionImage { get; set; }
            public string Description { get; set; }
            public string Color { get; set; }
            public string DateCreation { get; set; }
            public string UserCreation { get; set; }

            public List<EmotionSituation> EmotionSituation { get; set; } = new List<EmotionSituation>();
            public List<EmotionToDo> EmotionToDo { get; set; } = new List<EmotionToDo>();

            public Emotions()
            {
                Id = 0;
                Title = "";
                EmotionImage = "";
                Description = "";
                Color = "";
                DateCreation = "";
                UserCreation = "";
                EmotionSituation = new List<EmotionSituation>();
                EmotionToDo = new List<EmotionToDo>();
            }
        }
        public class EmotionSituation
        {
            public int Id { get; set; }
            public string Description { get; set; }
            public string DateCreation { get; set; }
            public string UserCreation { get; set; }
            // FK
            public int EmotionId { get; set; }
            public EmotionSituation()
            {
                Id = 0;
                Description = "";
                DateCreation = "";
                UserCreation = "";
            }
        }
        public class EmotionToDo
        {
            public int Id { get; set; }
            public string Description { get; set; }
            public string DateCreation { get; set; }
            public string UserCreation { get; set; }
            // FK
            public int EmotionId { get; set; }
            public EmotionToDo()
            {
                Id = 0;
                Description = "";
                DateCreation = "";
                UserCreation = "";
            }
        }

        public class Activity
        {
            [Key]
            public int ActivityId { get; set; }

            [Required]
            [MaxLength(100)]
            public string Name { get; set; } = string.Empty;

            [Required]
            public DateTime Date { get; set; }

            [Required]
            public TimeSpan Time { get; set; }

            [Required]
            public int DurationMinutes { get; set; }

            public string? Observations { get; set; }

            [Required]
            public string UserEmail { get; set; } = string.Empty;

            public string? Professional { get; set; }
            public string? Location { get; set; }
            public string? Attachment { get; set; }

            public bool RepeatWeekly { get; set; } = false;

            public int? MinutesBefore { get; set; }

            public bool IsCompleted { get; set; } = false;
            public string? CompletionComment { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.Now;

            [MaxLength(20)]
            public string? Color { get; set; } = "#a5d6a7";

            [NotMapped]
            public DateTime StartDateTime => Date.Date + Time;
        }
        public class EducationContent
        {
            public int Id { get; set; }

            // Informações principais
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public string Author { get; set; } = "";
            public string CreatedBy { get; set; } = "";
            public DateTime CreatedAt { get; set; } = DateTime.Now;

            // Classificação
            public string ContentType { get; set; } = "Artigo"; // Artigo, Curso, Vídeo, Evento
            public string FileType { get; set; } = "";          // Texto, Link, Imagem, Arquivo, Vídeo

            // Conteúdo e anexos
            public string? TextContent { get; set; }
            public string? Url { get; set; }
            public string? ImageFile { get; set; }
            public string? FilePath { get; set; }
            public string? Transcript { get; set; }
            public string? Tags { get; set; }

            // Moderação
            public string Status { get; set; } = "Pendente";
            public string? Moderator { get; set; }
            public DateTime? ModeratedAt { get; set; }
            public string? RejectionReason { get; set; }

            // Auditoria de alterações
            public string? LastEditedBy { get; set; }
            public DateTime? LastEditedAt { get; set; }

            // Auditoria de exclusão
            public string? DeletionRequestedBy { get; set; }
            public DateTime? DeletionRequestedAt { get; set; }

            // Extras (curso / evento)
            public int? ModuleOrder { get; set; }
            public string? CourseName { get; set; }
            public DateTime? EventDate { get; set; }
            public TimeSpan? EventTime { get; set; }
            public string? EventLocation { get; set; }

            // Relacionamento (1:N) com avaliações e progresso
            public ICollection<EducationProgress>? Progresses { get; set; }

            // Campo calculado 
            [NotMapped]
            public double AverageRating =>
                Progresses?.Where(p => p.Rating.HasValue).Any() == true
                    ? Math.Round(Progresses.Where(p => p.Rating.HasValue).Average(p => p.Rating!.Value), 1)
                    : 0;
        }
        public class EducationProgress
        {
            public int Id { get; set; }
            public int ContentId { get; set; }     // FK para EducationContent
            public string UserEmail { get; set; } = "";
            public bool IsRead { get; set; } = false;
            public bool IsFavorite { get; set; } = false;
            public int? Rating { get; set; }       // 1 a 5 estrelas
            public string? Comment { get; set; }
            public DateTime LastAccess { get; set; } = DateTime.Now;
            public double ProgressLevel { get; set; } = 0.0; // valor entre 0 e 1

            // Navegação
            public EducationContent? Content { get; set; }
        }

        public class EducationContentDto
        {
            // Dados básicos
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
            public string Author { get; set; } = "";
            public string CreatedBy { get; set; } = "";
            public string ContentType { get; set; } = "Artigo";
            public string FileType { get; set; } = "";

            // Conteúdo / uploads
            public string? TextContent { get; set; }
            public string? Url { get; set; }
            public string? Tags { get; set; }

            public IFormFile? File { get; set; }
            public IFormFile? Image { get; set; }

            // Curso / Evento
            public string? CourseName { get; set; }
            public int? ModuleOrder { get; set; }
            public DateTime? EventDate { get; set; }
            public TimeSpan? EventTime { get; set; }
            public string? EventLocation { get; set; }
        }
        public class EducationUpdateDto
        {
            public string? Title { get; set; }
            public string? Description { get; set; }
            public string? Author { get; set; }
            public string? ContentType { get; set; }
            public string? FileType { get; set; }
            public string? Url { get; set; }
            public string? Transcript { get; set; }
            public string? Tags { get; set; }
            public string? CourseName { get; set; }
            public int? ModuleOrder { get; set; }
            public DateTime? EventDate { get; set; }
            public string? EventTime { get; set; }
            public string? EventLocation { get; set; }

            // Arquivos enviados via formulário
            public IFormFile? ImageFile { get; set; }
            public IFormFile? FilePath { get; set; }

            // Texto puro (opcional)
            public string? TextContent { get; set; }
        }
    }

    public class Places
    {
        public int Id { get; set; }
        public string PlaceName { get; set; }
        public string Adress { get; set; }
        public string Category { get; set; }
        public string Phone { get; set; }
        public string OpeningHours {  get; set; }
        public string Latitude {  get; set; }
        public string Longitude { get; set; }
        public string DateCreation { get; set; }
        public string UserCreation { get; set; }

        public string PlacesCharacteristics { get; set; }
        public List<Evaluation> Evaluation { get; set; } = new List<Evaluation>();

        public Places()
        {
            Id = 0;
            PlaceName = "";
            Adress = "";
            Category = "";
            Phone = "";
            OpeningHours = "";
            Latitude = "";
            Longitude = "";
            DateCreation = "";
            UserCreation = "";
            PlacesCharacteristics ="";
            Evaluation = new List<Evaluation>();
        }
    }

    public class PlacesCharacteristics
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int PlaceId { get; set; }
        public string CharacteristicsCod { get; set; }
        public string CharacteristicsName { get; set; }
        public string DateCreation { get; set; }
        public string UserCreation { get; set; }

        public PlacesCharacteristics()
        {
            CharacteristicsCod = "";
            CharacteristicsName = "";
            DateCreation = "";
            UserCreation = "";
        }
    }
    public class Evaluation
    {
        public int Id { get; set; }
        public int PlaceId { get; set; }
        public string EvaluationNote { get; set; }
        public string Comment { get; set; }
        public string DateCreation { get; set; }
        public string UserCreation { get; set; }

        public Evaluation()
        {
            Id = 0;
            PlaceId = 0;
            EvaluationNote = "";
            Comment = "";
            DateCreation = "";
            UserCreation = "";
        }
    }

    //PERGUNTAS 
    public class PreDiagnosisQuestion
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(800)]
        public string? HelpText { get; set; }

        public int Order { get; set; }

        [MaxLength(60)]
        public string? Category { get; set; }

        public bool IsActive { get; set; } = true;

        [MaxLength(60)]
        public string FormKey { get; set; } = "mchat-rf";

        [MaxLength(8)]
        public string Locale { get; set; } = "pt-BR";
    }

    //RESPOSTAS / ENVIO 
    public class PreDiagnosisSubmission
    {
        [Key] public int Id { get; set; }

        [Required] public int UserId { get; set; }
        [MaxLength(120)]
        public string UserEmail { get; set; }= string.Empty;

        public int ScoreYes { get; set; }
        public int TotalAnswered { get; set; }

        [MaxLength(800)]
        public string? Guidance { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<PreDiagnosisAnswer> Answers { get; set; } = new();
    }

    public class PreDiagnosisAnswer
    {
        [Key] public int Id { get; set; }

        [Required, ForeignKey(nameof(Submission))]
        public int SubmissionId { get; set; }

        public PreDiagnosisSubmission Submission { get; set; } = null!;

        [Required] public int QuestionId { get; set; }

        [Required, MaxLength(3)]
        public string Value { get; set; } = "NAO"; // "SIM" ou "NAO" 
    }

    //DTOs 
    public class SubmitTestDto
    {
        public List<AnswerDto> Answers { get; set; } = new();
    }

    public class AnswerDto
    {
        public int QuestionId { get; set; }
        public string Value { get; set; } = "NAO";
    }

    public class SubmissionListItemDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ScoreYes { get; set; }
        public int TotalAnswered { get; set; }
        public string? Guidance { get; set; }
        public string? Level { get; set; }
    }

    //SUPORTE 

    // ----- Metadados dos questionários ----- 
    public class ScreeningForm
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(60)]
        public string Key { get; set; } = "mchat-rf";   // Ex: mchat-rf, scq, etc. 
        [Required, MaxLength(100)]
        public string Title { get; set; } = "M-CHAT-R/F";
        [MaxLength(8)]
        public string Locale { get; set; } = "pt-BR";
        [MaxLength(50)]
        public string AgeRange { get; set; } = "16-30m";          // Ex: "16-30m", "4-11a" 
        [MaxLength(400)]
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;
        [MaxLength(800)]
        public string? LegalNotice { get; set; }                 // Copyright, etc. 
    }

    // ----- Regras de pontuação / classificação ----- 
    public class ScreeningRule
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(60)]
        public string FormKey { get; set; } = "mchat-rf";
        [MaxLength(8)]
        public string Locale { get; set; } = "pt-BR";
        public int MinScore { get; set; }
        public int MaxScore { get; set; }
        [Required, MaxLength(30)]
        public string Level { get; set; } = "Baixa";
        [MaxLength(1000)]
        public string Guidance { get; set; } = "";
        public int DisplayOrder { get; set; } = 1;
    }

    // ----- Recomendações / orientações por nível ----- 
    public class ScreeningRecommendation
    {
        [Key] public int Id { get; set; }
        [Required, MaxLength(60)]
        public string FormKey { get; set; } = "mchat-rf";
        [MaxLength(8)]
        public string Locale { get; set; } = "pt-BR";
        [Required, MaxLength(30)]
        public string Level { get; set; } = "Baixa";
        [MaxLength(120)]
        public string Title { get; set; } = "Acompanhe o desenvolvimento";
        [MaxLength(800)]
        public string Body { get; set; } = "Recomendações conforme resultado do teste.";
        [MaxLength(300)] public string? LinkUrl { get; set; }
        [MaxLength(120)]
        public string? LinkLabel { get; set; }
        public int DisplayOrder { get; set; } = 1;
    }

    // ----- Links e conteúdos úteis ----- 
    public class HelpfulResource
    {
        [Key] public int Id { get; set; }
        [MaxLength(60)]
        public string FormKey { get; set; } = "mchat-rf";
        [MaxLength(8)]
        public string Locale { get; set; } = "pt-BR";
        [Required, MaxLength(120)]
        public string Title { get; set; } = "Guia de Acolhimento";
        [MaxLength(400)]
        public string Description { get; set; } = "";
        [Required, MaxLength(300)]
        public string Url { get; set; } = "";
        public int DisplayOrder { get; set; } = 1;
    }

    // ----- Consentimento de uso ----- 
    public class ScreeningConsent
    {
        [Key] public int Id { get; set; }
        [Required] public int UserId { get; set; }
        public DateTime ConsentedAt { get; set; } = DateTime.UtcNow;
        [MaxLength(60)]
        public string FormKey { get; set; } = "mchat-rf";
        [MaxLength(8)]
        public string Locale { get; set; } = "pt-BR";
        public bool AcceptedPrivacy { get; set; } = true;
        public bool AgreedShareWithCircle { get; set; } = false;
    }

    // -------------------------- HISTÓRIAS -----------------------
    public class EmotionStory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        public string UserCreation { get; set; }

        public ICollection<EmotionScene> EmotionScenes { get; set; } = new List<EmotionScene>();
    }

    public class EmotionScene
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // 👈 ADICIONE ESTA LINHA
        public int Id { get; set; }

        public int StoryId { get; set; }

        [ForeignKey("StoryId")]
        public EmotionStory Story { get; set; }

        public string SceneText { get; set; }
        public string SceneImage { get; set; }

        public ICollection<EmotionChoice> EmotionChoices { get; set; }
    }

    public class EmotionChoice
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]  // 👈 também aqui
        public int Id { get; set; }

        public int SceneId { get; set; }

        [ForeignKey("SceneId")]
        public EmotionScene Scene { get; set; }

        public string ChoiceText { get; set; }
        public string ChoiceImage { get; set; }

        public string ResultType { get; set; }
        public int? NextSceneId { get; set; }
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IconUrl { get; set; }
        public List<Pictogram> Pictograms { get; set; }
    }

    public class Pictogram
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public string VoiceUrl { get; set; }

        // 🔹 Relação com categoria
        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }

    public class Message
    {
        public int Id { get; set; }
        public int UserProfileId { get; set; }
        public List<Pictogram> Pictograms { get; set; }
        public string Text { get; set; }
        public DateTime SentAt { get; set; }
    }

    public class FavoriteItem
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public List<Pictogram> Pictograms { get; set; }
        public string Text { get; set; }
    }

    // ========================= FÓRUM =========================

    public class ForumCategory
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        [MaxLength(200)] public string? Description { get; set; }
        [MaxLength(100)] public string Slug { get; set; } = string.Empty;

        public bool IsPrivate { get; set; } = false;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;

        public ICollection<ForumThread> Threads { get; set; } = new List<ForumThread>();
    }

    public class ForumThread
    {
        [Key] public int Id { get; set; }

        [Required] public int CategoryId { get; set; }
        public ForumCategory? Category { get; set; }

        [Required, MaxLength(200)] public string Title { get; set; } = string.Empty;
        [Required, MaxLength(120)] public string AuthorEmail { get; set; } = string.Empty;

        public bool IsLocked { get; set; } = false;
        public bool IsPinned { get; set; } = false;
        public int Views { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        public ICollection<ForumPost> Posts { get; set; } = new List<ForumPost>();
        public ICollection<ThreadTag> ThreadTags { get; set; } = new List<ThreadTag>();
        public ICollection<ThreadSubscription> Subscriptions { get; set; } = new List<ThreadSubscription>();
    }

    public class ForumPost
    {
        [Key] public int Id { get; set; }

        [Required] public int ThreadId { get; set; }
        public ForumThread? Thread { get; set; }

        [Required, MaxLength(120)] public string AuthorEmail { get; set; } = string.Empty;
        [Required, MaxLength(3000)] public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EditedAt { get; set; }
        public bool IsDeleted { get; set; } = false;

        // Denúncias
        public int ReportsCount { get; set; } = 0;
        public bool IsHidden { get; set; } = false;
        public DateTime? HiddenAt { get; set; }

        // Remoção/moderação
        [MaxLength(120)] public string? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }

        public ICollection<ForumAttachment> Attachments { get; set; } = new List<ForumAttachment>();
        public ICollection<PostReaction> Reactions { get; set; } = new List<PostReaction>();
    }

    public class ForumAttachment
    {
        [Key] public int Id { get; set; }

        [Required] public int PostId { get; set; }
        public ForumPost? Post { get; set; }

        [MaxLength(255)] public string FileName { get; set; } = string.Empty;
        [MaxLength(255)] public string FilePath { get; set; } = string.Empty;
        [MaxLength(80)] public string MimeType { get; set; } = string.Empty;

        public long SizeBytes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ForumTag
    {
        [Key] public int Id { get; set; }

        [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string Slug { get; set; } = string.Empty;

        public ICollection<ThreadTag> ThreadTags { get; set; } = new List<ThreadTag>();
    }

    public class ThreadTag
    {
        public int ThreadId { get; set; }
        public ForumThread? Thread { get; set; }

        public int TagId { get; set; }
        public ForumTag? Tag { get; set; }
    }

    public class PostReaction
    {
        [Key] public int Id { get; set; }

        [Required] public int PostId { get; set; }
        public ForumPost? Post { get; set; }

        [Required, MaxLength(120)] public string UserEmail { get; set; } = string.Empty;

        // tipos: like, smile, heart, joy, wow, love...
        [MaxLength(20)] public string Type { get; set; } = "like";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ThreadSubscription
    {
        [Key] public int Id { get; set; }

        [Required] public int ThreadId { get; set; }
        public ForumThread? Thread { get; set; }

        [Required, MaxLength(120)] public string UserEmail { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class PostReport
    {
        [Key] public int Id { get; set; }

        [Required] public int PostId { get; set; }
        public ForumPost? Post { get; set; }

        [Required, MaxLength(120)] public string ReporterEmail { get; set; } = string.Empty;
        [MaxLength(300)] public string Reason { get; set; } = "inadequado";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class ThreadVisit
    {
        [Key] public int Id { get; set; }

        [Required] public int ThreadId { get; set; }
        public ForumThread? Thread { get; set; }

        [Required, MaxLength(120)] public string UserEmail { get; set; } = string.Empty;

        public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
    }
    public class PostModerationAction
    {
        [Key] public int Id { get; set; }

        [Required] public int PostId { get; set; }
        public ForumPost? Post { get; set; }

        // "keep" | "remove"
        [Required, MaxLength(10)] public string Decision { get; set; } = "keep";
        [Required, MaxLength(120)] public string ModeratorEmail { get; set; } = string.Empty;
        [MaxLength(300)] public string? Note { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    // ========================= DTOs / VMs =========================

    // Categorias
    public sealed class CategoryCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsPrivate { get; set; } = false;
    }

    public sealed class CategoryVm
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int ThreadsCount { get; set; }
        public bool IsPrivate { get; set; }
    }

    // Threads
    public sealed class ThreadCreateDto
    {
        public int CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? FirstPostContent { get; set; }
        public List<string>? Tags { get; set; }
    }

    public sealed class ThreadVm
    {
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
        public bool IsLocked { get; set; }
        public bool IsPinned { get; set; }
        public int Views { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<string> Tags { get; set; } = Array.Empty<string>();
    }

    // Posts
    public sealed class PostCreateDto
    {
        public int ThreadId { get; set; }
        public string Content { get; set; } = string.Empty;
    }

    public sealed class AttachmentVm
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string MimeType { get; set; } = "application/octet-stream";
        public long SizeBytes { get; set; }
    }

    // PostVm com dicionário de reações
    public sealed class PostVm
    {
        public int Id { get; set; }
        public int ThreadId { get; set; }
        public string AuthorEmail { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string? AuthorPhotoUrl { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public int Likes { get; set; }
        public Dictionary<string, int> Reactions { get; set; } = new();
        public IEnumerable<AttachmentVm> Attachments { get; set; } = Array.Empty<AttachmentVm>();
    }
    public sealed class ForumNotificationDto
    {
        public int ThreadId { get; set; }
        public string ThreadTitle { get; set; } = "";
        public int CategoryId { get; set; }
        public DateTime LastActivityAt { get; set; }
        public string LastPostPreview { get; set; } = "";
        public int RecentPostsCount { get; set; }
    }

    // Denúncia / Moderação
    public sealed class PostReportDto
    {
        public string Reason { get; set; } = "inadequado";
        public string? Details { get; set; }
    }

    public sealed class ResolveReportDto
    {
        public string? Decision { get; set; } // "keep" | "remove"
        public string? Moderator { get; set; }
        public string? Note { get; set; }
    }

    public sealed class UpdateModerationActionDto
    {
        public string Decision { get; set; } = "keep";
        public string? Note { get; set; }
    }

    public sealed class ModeratedPostVm
    {
        public int Id { get; set; }
        public int ThreadId { get; set; }
        public string ThreadTitle { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public string Decision { get; set; } = "keep";
        public string? Moderator { get; set; }
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }

        public int ReportsCount { get; set; }
        public bool IsHidden { get; set; }
        public DateTime? ReportedAt { get; set; }
    }

    // ========================= Paginação =========================
    public sealed class PagedResult<T>
    {
        public IEnumerable<T> Items { get; }
        public int Total { get; }
        public int Page { get; }
        public int PageSize { get; }

        public PagedResult(IEnumerable<T> items, int total, int page, int pageSize)
        {
            Items = items;
            Total = total;
            Page = page;
            PageSize = pageSize;
        }
    }

    // ========= Configuração/Perfil do SOS =========
    public class SosProfile
    {
        public int Id { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string UserEmail { get; set; } = default!; // dono das configs

        [MaxLength(500)]
        public string? DefaultMessage { get; set; } // texto automático explicando a condição

        [MaxLength(4000)]
        public string? FirstAidInstructions { get; set; } // instruções personalizadas

        // Preferências de ativação
        public bool EnableVoiceActivation { get; set; } = true;
        public bool EnableLongPressActivation { get; set; } = true;

        // Comportamento offline
        public bool AllowOfflineQueue { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    // ========= Contatos de Emergência =========
    public class SosContact
    {
        public int Id { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string UserEmail { get; set; } = default!; // dono do contato

        [Required, MaxLength(120)]
        public string Name { get; set; } = default!;

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(40)]
        public string? Phone { get; set; } // formato livre; validação fica no service/front

        [MaxLength(20)]
        public string PreferredChannel { get; set; } = "email"; // email|sms|whatsapp|call|push

        public bool IsPrimary { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public class TwilioSettings
    {
        public string? AccountSid { get; set; }
        public string? AuthToken { get; set; }
        public string? FromSms { get; set; }        // ex: +15005550006
        public string? FromWhatsApp { get; set; }   // ex: whatsapp:+14155238886
        public string? FromVoice { get; set; }      // ex: +15005550006
    }

    // ========= Registro de Alerta (histórico) =========
    public class SosAlert
    {
        public int Id { get; set; }

        [Required, EmailAddress, MaxLength(200)]
        public string UserEmail { get; set; } = default!; // quem acionou

        [MaxLength(600)]
        public string? Message { get; set; } // mensagem enviada (do profile ou custom)

        // Localização (pode vir nulo se offline/sem permissão)
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public double? AccuracyMeters { get; set; }

        [MaxLength(20)]
        public string TriggerSource { get; set; } = "longpress"; // longpress|voice|ui|api

        public bool ConfirmedByUser { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relacionamento: destinatários
        public List<SosAlertRecipient> Recipients { get; set; } = new();
    }

    // ========= Destinatários do Alerta (uma linha por envio) =========
    public class SosAlertRecipient
    {
        public int Id { get; set; }

        [ForeignKey(nameof(SosAlert))]
        public int SosAlertId { get; set; }
        public SosAlert SosAlert { get; set; } = default!;

        [MaxLength(120)]
        public string? ContactName { get; set; }

        [EmailAddress, MaxLength(200)]
        public string? ContactEmail { get; set; }

        [MaxLength(40)]
        public string? ContactPhone { get; set; }

        [MaxLength(20)]
        public string Channel { get; set; } = "email"; // email|sms|whatsapp|call|push

        [MaxLength(20)]
        public string DeliveryStatus { get; set; } = "queued"; // queued|sent|delivered|failed

        [MaxLength(1000)]
        public string? DeliveryResponse { get; set; } // log/erro do provedor

        public DateTime? SentAt { get; set; }
    }
}
