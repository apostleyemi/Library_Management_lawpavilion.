using MainService.Application.Dtos;
using MainService.Application.Interfaces;
using MainService.Infrastructure.Data;
using MainService.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace MainService.Infrastructure.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AppDbContext _context;

        public BookRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<GenericResponse<BookDto>> CreateAsync(CreateBookDto dto)
        {
            if (dto == null) return GenericResponse<BookDto>.Fail("Invalid book data", 400);

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                ISBN = dto.ISBN,
                PublishedDate = dto.PublishedDate
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            var result = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate
            };

            return GenericResponse<BookDto>.Created(result);
        }

        public async Task<GenericResponse<bool>> DeleteAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return GenericResponse<bool>.Fail("Book not found", 404);

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();

            return GenericResponse<bool>.Ok(true);
        }

        public async Task<GenericResponse<PagedResult<BookDto>>> GetAllAsync(string? search = null, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber <= 0) pageNumber = 1;
            if (pageSize <= 0) pageSize = 10;

            var query = _context.Books.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalized = search.Trim().ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(normalized) || b.Author.ToLower().Contains(normalized));
            }

            var total = await query.CountAsync();
            var items = await query
                .OrderBy(b => b.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = items.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                ISBN = b.ISBN,
                PublishedDate = b.PublishedDate
            }).ToList();

            var paged = new PagedResult<BookDto>
            {
                Items = dtos,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = total,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize)
            };

            return GenericResponse<PagedResult<BookDto>>.Ok(paged);
        }

        public async Task<GenericResponse<BookDto>> GetByIdAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return GenericResponse<BookDto>.Fail("Book not found", 404);

            var dto = new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedDate = book.PublishedDate
            };

            return GenericResponse<BookDto>.Ok(dto);
        }

        public async Task<GenericResponse<bool>> UpdateAsync(int id, CreateBookDto dto)
        {
            if (dto == null) return GenericResponse<bool>.Fail("Invalid book data", 400);

            var book = await _context.Books.FindAsync(id);
            if (book == null) return GenericResponse<bool>.Fail("Book not found", 404);

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.ISBN = dto.ISBN;
            book.PublishedDate = dto.PublishedDate;

            await _context.SaveChangesAsync();

            return GenericResponse<bool>.Ok(true);
        }
    }
}
