using hmWevAPI.DTO;
using hmWevAPI.Models;

namespace hmWevAPI.Services
{
    public interface IProudctService
    {
        void CreateProdDto(List<ProudctsDto.CreateProdDto> proudcts);
        void createProds(List<Proudct> proudcts);
        bool CreateProudcts(List<ProudctsDto.CreateProdDto> proudcts);
        int CreateProudctsWithProc(ProudctsDto.CreateProdDto proudcts);
        bool delProd(int id);
        ProudctsDto.ProudctCategoryDto? GetProudctById(int id);
        List<Proudct> GetProudctByName();
        List<ProudctsDto.ProudctCategoryDto> GetProudctCategoryDtoWithCategory();
        List<Proudct> GetProuduct(string id);
        List<ProudctsDto.ReadProudctDto> GetProuductdto();
        List<Proudct> GetProuductWithCategory();
        List<ProudctsDto.ReadProudctDto> GetReadProudctDtoByName();
    }
}