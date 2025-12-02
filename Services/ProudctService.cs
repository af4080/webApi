using hmWevAPI.DTO;
using hmWevAPI.Models;
using hmWevAPI.Repositories;
using Microsoft.Data.SqlClient;
using static hmWevAPI.DTO.ProudctsDto;

namespace hmWevAPI.Services
{
    public class ProudctService
    {

        #region CRUD
        //dto
        //get
        public List<ProudctCategoryDto> GetProudctCategoryDtoWithCategory()
        {
            return _repository.GetProudctCategoryDtoWithCategory();
        }

        //getById
        public ProudctCategoryDto? GetProudctById(int id)
        {
            return _repository.GetProudctById(id);


        }

        //delete
        public bool delProd(int id)
        {

            return _repository.delProd(id);
        }
        //proc
        //post
        public int CreateProudctsWithProc(CreateProdDto proudcts)
        {
            return _repository.CreateProudctsWithProc(proudcts);

        }

        #endregion

        #region extre


        private readonly ProudctRepository _repository = new();
        //dto
        public List<ReadProudctDto> GetProuductdto()
        {
            return _repository.GetProuductdto();
        }


        public List<Proudct> GetProuduct(string id)
        {
            return _repository.GetProuduct(id);
        }

        public List<Proudct> GetProudctByName()
        {
            return _repository.GetProudctByName();

        }
        //dto
        public List<ReadProudctDto> GetReadProudctDtoByName()
        {
            return _repository.GetReadProudctDtoByName();

        }

        public List<Proudct> GetProuductWithCategory()
        {
            return _repository.GetProuductWithCategory();
        }




        public void createProds(List<Proudct> proudcts)
        {
            _repository.createProds(proudcts);
        }

        //dto
        public void CreateProdDto(List<CreateProdDto> proudcts)
        {
            _repository.CreateProdDto(proudcts);
        }

        public bool CreateProudcts(List<CreateProdDto> proudcts)
        {
            return _repository.CreateProudcts(proudcts);
        }



        #endregion
    }
}


