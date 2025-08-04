using ChurrascoAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ChurrascoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MediaController : ControllerBase
    {
        [HttpPost("Churrasco")]
        public ActionResult Post([FromBody] List<ConvidadosDTO> convidados)
        {
            var resumo = new ResumoChurrascoDTO();
            var resumoChurras = new List<ResumoChurrascoDTO>();

            foreach (var convidado in convidados)
            {
                
                if (convidado.Idade <= 10)
                {
                    resumo.TotalCriancas++;
                    resumo.TotalConvidados++;
                    resumo.KilosDeCarne += 0.2m;
                    resumo.LitrosDeBebida += 0.6m;
                }
               
                else if (convidado.Sexo == "Masculino")
                {
                    resumo.TotalHomens++;
                    resumo.TotalConvidados++;
                    resumo.KilosDeCarne += 0.4m;
                    resumo.LitrosDeBebida += 1.2m;
                }
               
                else if (convidado.Sexo == "Feminino")
                {
                    resumo.TotalMulheres++;
                    resumo.TotalConvidados++;
                    resumo.KilosDeCarne += 0.3m;
                    resumo.LitrosDeBebida += 1.0m;
                }
            }

            resumoChurras.Add(new ResumoChurrascoDTO
            {

                TotalConvidados = resumo.TotalConvidados,
                TotalHomens = resumo.TotalHomens,
                TotalMulheres = resumo.TotalMulheres,
                TotalCriancas = resumo.TotalCriancas,
                KilosDeCarne = resumo.KilosDeCarne,
                LitrosDeBebida = resumo.LitrosDeBebida
            });
            return Ok(resumoChurras);



        }
    }
}



