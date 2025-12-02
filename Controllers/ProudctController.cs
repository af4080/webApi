using hmWevAPI.Models;
using hmWevAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static hmWevAPI.DTO.ProudctsDto;

namespace hmWevAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProudctController : ControllerBase

    {
        private readonly IProudctService _proudctService;

        public ProudctController(IProudctService proudctService)
        {
             _proudctService = proudctService;   
        }
        #region crud
        //get
        [HttpGet]
        [Route("GetProuductWithCategory")]
        public IActionResult GetProudctCategoryDtoWithCategory()
        {
            return Ok(_proudctService.GetProudctCategoryDtoWithCategory());
        }
        //getbyid
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetProudctById([FromRoute] int id)
        {
            ProudctCategoryDto? res = _proudctService.GetProudctById(id);
            if (res != null)
            {
                return Ok(res);
            }
            else
            return BadRequest("no such proudct");
        
        }
        //delete
        [HttpDelete]
        [Route("{id}")]
        public IActionResult delProd([FromRoute] int id)
        {
            return Ok(_proudctService.delProd(id));
        }
        //post
        [HttpPost]
        [Route("addProudctWithProc")]
        public IActionResult addProudctWithProc([FromBody] CreateProdDto prods)

        {
            try
            {

                return Ok(_proudctService.CreateProudctsWithProc(prods));
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }
        #endregion


        #region extra
 

        //[HttpGet]
        //public IActionResult GetProuductdto()
        //{

        //    return Ok(_proudctService.GetProuductdto());
        //}


        //Category c = new Category();

        //[HttpGet]
        //[Route("GetCategories/{id}")]
        //public IActionResult GetCategories([FromBody] string id)
        //{
        //    return Ok(_proudctService.GetProuduct(id));
        //}
        //[HttpGet]
        //[Route("GetProudctByName")]
        //public IActionResult GetProudctByName()
        //{
        //    return Ok(_proudctService.GetProudctByName());
        //}






        //[HttpPost]
        //[Route("addProudcts")]
        //public IActionResult createProds([FromBody] List<Proudct> prods)

        //{
        //    try
        //    {
        //        _proudctService.createProds(prods);
        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {

        //        return BadRequest(ex.Message);
        //    }

        //}
        //[HttpPost]
        //[Route("addProudctsDto")]
        //public IActionResult CreateProdDto([FromBody] List<CreateProdDto> prods)

        //{
        //    try
        //    {
        //        _proudctService.CreateProdDto(prods);
        //        return Ok();
        //    }
        //    catch (Exception ex)
        //    {

        //        return BadRequest(ex.Message);
        //    }
        //}

        //[HttpPost]
        //[Route("createProudcts")]
        //public IActionResult createProudcts([FromBody] List<CreateProdDto> prods)

        //{
        //    try
        //    {

        //        return Ok(_proudctService.CreateProudcts(prods));
        //    }
        //    catch (Exception ex)
        //    {

        //        return BadRequest(ex.Message);
        //    }
        //}
        #endregion


    }
    

    
}
