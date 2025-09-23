using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Collections.Generic;
using System.Security.Policy;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Globalization;
using static BeEspectro.Models.ClassBeEspectro;
using System.Text.Json.Serialization;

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
            public DateTime? DateCreation { get; set; }
            public MyCircle()
            {
                Id = 0;
                UserEmail = "";
                Name = "";               
                Email = "";
                Photo = "";
                NickName = "";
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

    }
}
