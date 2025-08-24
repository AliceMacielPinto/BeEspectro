using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Collections.Generic;
using System.Security.Policy;
using System.ComponentModel.DataAnnotations;
using System.Net;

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
                DateCreation = "";
            }
        }

    }
}
