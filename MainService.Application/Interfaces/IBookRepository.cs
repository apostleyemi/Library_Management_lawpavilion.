using MainService.Application.Dtos;

namespace MainService.Application.Interfaces
{
    public interface IBookRepository
    {
        Task<GenericResponse<PagedResult<BookDto>>> GetAllAsync(string? search = null, int pageNumber = 1, int pageSize = 10);
        Task<GenericResponse<BookDto>> GetByIdAsync(int id);
        Task<GenericResponse<BookDto>> CreateAsync(CreateBookDto dto);
        Task<GenericResponse<bool>> UpdateAsync(int id, CreateBookDto dto);
        Task<GenericResponse<bool>> DeleteAsync(int id);
    }
}
