using SportBook.Core.Entities;
using SportBook.Core.Exceptions;
using SportBook.Core.Interfaces;
using SportBook.Services.Interfaces;
using System.Net;

namespace SportBook.Services.Services
{
    public class CanchaService : ICanchaService
    {
        public readonly IUnitOfWork _unitOfWork;

        public CanchaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Cancha>> GetAllCanchasAsync()
        {
            var canchas = await _unitOfWork.CanchaRepository.GetAll();

            return canchas
                .Where(x => x.Activa == true)
                .OrderBy(x => x.Nombre);
        }

        public async Task<Cancha?> GetCanchaByIdAsync(long id)
        {
            return await _unitOfWork.CanchaRepository.GetById(id);
        }

        public async Task<bool> InsertCancha(Cancha cancha)
        {
            var tipo = await _unitOfWork.TipoCanchaRepository
                .GetById(cancha.IdTipoCancha);

            if (tipo == null)
            {
                throw new BusinessException(
                    "El tipo de cancha no existe.",
                    HttpStatusCode.BadRequest);
            }

            await _unitOfWork.CanchaRepository.Add(cancha);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateCancha(Cancha cancha)
        {
            var tipo = await _unitOfWork.TipoCanchaRepository
                .GetById(cancha.IdTipoCancha);

            if (tipo == null)
            {
                throw new BusinessException(
                    "El tipo de cancha no existe.",
                    HttpStatusCode.BadRequest);
            }

            _unitOfWork.CanchaRepository.Update(cancha);

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public async Task DeleteCancha(long id)
        {
            await _unitOfWork.CanchaRepository.Delete(id);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}