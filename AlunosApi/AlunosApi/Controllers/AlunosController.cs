using AlunosApi.Models;
using AlunosApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AlunosApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Produces("application/json")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class AlunosController : ControllerBase
    {
        private IAlunoService _alunoService;

        public AlunosController(IAlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpGet]
        //[ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IAsyncEnumerable<Aluno>>> GetAlunos()
        {
            try
            {
                var alunos = await _alunoService.GetAlunos();
                return Ok(alunos);

            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "erro ao retornar aluno");
            }
        }

        [HttpGet("AlunoPorNome")]
        public async Task<ActionResult<IAsyncEnumerable<Aluno>>> GetAlunosByName([FromQuery] string nome)
        {
            try
            {
                var alunos = await _alunoService.GetAlunosByNome(nome);
                if(alunos.Count() == 0)
                {
                    return NotFound($"não existem alunos com o nome: {nome}");
                }
                return Ok(alunos);
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "erro ao retornar aluno");
            }
        }

        [HttpGet("{id:int}", Name = "GetAluno")]
        public async Task<ActionResult<Aluno>> GetAluno(int id)
        {
            try
            {
                var aluno = await _alunoService.GetAluno(id);
                if (aluno == null)
                {
                    return NotFound($"não existem alunos com o identificador: {id}");
                }
                return Ok(aluno);
            }    
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "erro ao retornar aluno");
            }
        }

        [HttpPost]
        public async Task<ActionResult> Create (Aluno aluno)
        {
            try
            {

                await _alunoService.CreateAluno(aluno);
                return CreatedAtRoute(nameof(GetAluno), new { id = aluno.Id }, aluno);

            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "algo deu errado");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> Edit(int id, [FromBody] Aluno aluno)
        {
            try
            {

                if(aluno.Id == id)
                {
                    await _alunoService.UpdateAluno(aluno);
                    return Ok($"Aluno com id = {id} foi atualizado com sucesso!");
                }
                else
                {
                    return BadRequest("Dados inconsistentes");
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "algo deu errado");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {

                var aluno = await _alunoService.GetAluno(id);

                if(aluno != null)
                {
                    await _alunoService.DeleteAluno(aluno);
                    return Ok($"aluno de id = {id} foi removido com sucesso");
                }
                else
                {
                    return NotFound($"aluno com id = {id} não encontradpo");
                }
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "algo deu errado");
            }
        }

    }
}
