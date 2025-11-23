
namespace OrderProducts.Service
{
    public class GeneralService<T , TAddDTO , TDeleteDTO , TGetAllDTO , TGetByIdDTO , TUpdateDTO>
        where T : BaseModel
        where TAddDTO : IAddDTO<T>
        where TDeleteDTO : IDeleteDTO<T>
        where TGetAllDTO : IGetAllDTO<T>
        where TGetByIdDTO : IGetByIdDTO<T>
        where TUpdateDTO : IUpdateDTO<T>

    {
        private readonly GeneralRepository<T> _GenRepository;
        private readonly IMapper _mapper;
        public GeneralService(GeneralRepository<T> GRepo , IMapper mapper)
        { 
           _GenRepository = GRepo;
            _mapper = mapper;
        }

        public async Task<TGetByIdDTO> GetById(int id)
        {
            T item= await _GenRepository.GetById(id);
            TGetByIdDTO itemByIdDTO = _mapper.Map<TGetByIdDTO>(item);

            return itemByIdDTO;
        }

        public async Task<TGetByIdDTO> GetByIdWithTracking(int id)
        {
            T item = await _GenRepository.GetByIdWithTracking(id);
            TGetByIdDTO itemByIdDTO = _mapper.Map<TGetByIdDTO>(item);

            return itemByIdDTO;
        }

        public async Task<IEnumerable<TGetAllDTO>>GetAll()
        {
           var itemsList = await _GenRepository.GetAll().ToListAsync();
            var DTOList = _mapper.Map<IEnumerable<TGetAllDTO>>(itemsList);
            return DTOList;
        }

        public async Task AddItem(TAddDTO itemDTO)
        {
            T item = _mapper.Map<T>(itemDTO);
            await _GenRepository.Add(item);

        }

        public async Task Update(TUpdateDTO entityDTO)
        {
            T Existitem = await _GenRepository.GetByIdWithTracking(entityDTO.ID);
            if (Existitem != null)
            {
                _mapper.Map(entityDTO , Existitem);
                await _GenRepository.Update(Existitem);
            }
            else
                return;
        }

        public async Task SoftDelete(TDeleteDTO entityDTO)
        {
           // T Existitem = await _GenRepository.GetByIdWithTracking(entityDTO.Id);
            

                await _GenRepository.SoftDeleteById(entityDTO.Id);
           
        }
    }
}
