using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using static BeEspectro.Models.ClassBeEspectro;
using Google.Apis.Auth;
using Microsoft.Extensions.Caching.Memory;
using BeEspectro.Services;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using BeEspectro.Models.Dtos;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public StoriesController(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        [HttpPost("CreateStory")]
        public IActionResult CreateStory([FromBody] EmotionStoryDto storyDto)
        {
            try
            {
                erros.Clear();
                if (storyDto == null)
                    return BadRequest("História inválida.");

                // 🔹 Cria a história principal
                var story = new EmotionStory
                {
                    Title = storyDto.Title,
                    Description = storyDto.Description,
                    UserCreation = storyDto.UserCreation
                };

                _context.EmotionStory.Add(story);
                _context.SaveChanges(); // gera o ID da história

                // 🔹 Primeiro passo: criar cenas e salvar (para gerar IDs)
                var sceneList = new List<EmotionScene>();

                foreach (var sceneDto in storyDto.EmotionScenes)
                {
                    var scene = new EmotionScene
                    {
                        StoryId = story.Id,
                        SceneText = sceneDto.SceneText,
                        SceneImage = sceneDto.SceneImage
                    };
                    _context.EmotionScene.Add(scene);
                    _context.SaveChanges(); // gera o ID da cena
                    sceneList.Add(scene);

                    // 🔹 Adiciona choices com NextSceneId = null por enquanto
                    if (sceneDto.EmotionChoices != null)
                    {
                        foreach (var choiceDto in sceneDto.EmotionChoices)
                        {
                            var choice = new EmotionChoice
                            {
                                SceneId = scene.Id,
                                ChoiceText = choiceDto.ChoiceText,
                                ChoiceImage = choiceDto.ChoiceImage,
                                ResultType = choiceDto.ResultType,
                                NextSceneId = null // será atualizado depois
                            };
                            _context.EmotionChoice.Add(choice);
                        }
                    }
                }

                _context.SaveChanges(); // 🔸 salva tudo (gera todos IDs)

                // 🔹 Segundo passo: atualizar os NextSceneId
                for (int i = 0; i < storyDto.EmotionScenes.Count; i++)
                {
                    var sceneDto = storyDto.EmotionScenes[i];
                    var dbScene = sceneList[i]; // cena correspondente no banco

                    if (sceneDto.EmotionChoices != null)
                    {
                        for (int j = 0; j < sceneDto.EmotionChoices.Count; j++)
                        {
                            var choiceDto = sceneDto.EmotionChoices[j];

                            // Se houver índice da próxima cena, mapeia para o ID real
                            if (choiceDto.NextSceneIndex != null)
                            {
                                var nextIndex = (int)choiceDto.NextSceneIndex;
                                if (nextIndex >= 0 && nextIndex < sceneList.Count)
                                {
                                    var nextSceneId = sceneList[nextIndex].Id;

                                    var choice = _context.EmotionChoice
                                        .FirstOrDefault(c => c.SceneId == dbScene.Id && c.ChoiceText == choiceDto.ChoiceText);

                                    if (choice != null)
                                    {
                                        choice.NextSceneId = nextSceneId;
                                    }
                                }
                            }
                        }
                    }
                }

                _context.SaveChanges(); // 🔸 salva as atualizações de NextSceneId

                // 🔹 Retorna a história completa
                var createdStory = _context.EmotionStory
                    .Include(s => s.EmotionScenes)
                    .ThenInclude(e => e.EmotionChoices)
                    .FirstOrDefault(s => s.Id == story.Id);

                return Ok(createdStory);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }


        // ----------------- READ ALL BY USER -----------------
        // ----------------- READ ALL BY USER -----------------
        [HttpGet("GetStories")]
        public IActionResult GetStories()
        {
            try
            {
                erros.Clear();

                var stories = _context.EmotionStory
                    .Include(s => s.EmotionScenes)
                    .ThenInclude(e => e.EmotionChoices)
                    .ToList();

                var storiesDto = stories.Select(story => new EmotionStoryDto
                {
                    Id = story.Id, // 👈 Inclui o Id da história
                    Title = story.Title,
                    Description = story.Description,
                    UserCreation = story.UserCreation,
                    EmotionScenes = story.EmotionScenes.Select(scene => new EmotionSceneDto
                    {
                        Id = scene.Id, // 👈 Inclui o Id da cena
                        SceneText = scene.SceneText,
                        SceneImage = scene.SceneImage,
                        EmotionChoices = scene.EmotionChoices.Select(choice => new EmotionChoiceDto
                        {
                            Id = choice.Id, // 👈 Inclui o Id da escolha
                            ChoiceText = choice.ChoiceText,
                            ChoiceImage = choice.ChoiceImage,
                            ResultType = choice.ResultType,
                            NextSceneId = choice.NextSceneId
                        }).ToList()
                    }).ToList()
                }).ToList();

                return Ok(storiesDto);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }



        [HttpGet("GetStory/{id}")]
        public IActionResult GetStory(int id)
        {
            try
            {
                erros.Clear();

                var story = _context.EmotionStory
                    .Include(s => s.EmotionScenes)
                    .ThenInclude(e => e.EmotionChoices)
                    .FirstOrDefault(s => s.Id == id);

                if (story == null)
                    return NotFound("História não encontrada.");

                // 🔹 Mapeia incluindo os IDs
                var storyDto = new EmotionStoryDto
                {
                    Id = story.Id,
                    Title = story.Title,
                    Description = story.Description,
                    UserCreation = story.UserCreation,
                    EmotionScenes = story.EmotionScenes.Select(scene => new EmotionSceneDto
                    {
                        Id = scene.Id,
                        SceneText = scene.SceneText,
                        SceneImage = scene.SceneImage,
                        EmotionChoices = scene.EmotionChoices.Select(choice => new EmotionChoiceDto
                        {
                            Id = choice.Id,
                            ChoiceText = choice.ChoiceText,
                            ChoiceImage = choice.ChoiceImage,
                            ResultType = choice.ResultType,
                            NextSceneId = choice.NextSceneId
                        }).ToList()
                    }).ToList()
                };

                return Ok(storyDto);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteStory/{id}")]
        public IActionResult DeleteStory(int id)
        {
            try
            {
                erros.Clear();
                var story = _context.EmotionStory
                    .Include(s => s.EmotionScenes)
                    .ThenInclude(e => e.EmotionChoices)
                    .FirstOrDefault(s => s.Id == id);

                if (story == null)
                    return NotFound("História não encontrada.");

                _context.EmotionStory.Remove(story);
                _context.SaveChanges();

                return Ok($"História {id} removida com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
    }
}