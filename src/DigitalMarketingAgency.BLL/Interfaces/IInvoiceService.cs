using DigitalMarketingAgency.BLL.DTOs;
using DigitalMarketingAgency.DAL.Enums;

namespace DigitalMarketingAgency.BLL.Interfaces;

public interface IInvoiceService : ICrudService<InvoiceDto>
{
    Task<List<InvoiceDto>> GetAllAsync(string? search = null, InvoiceStatus? status = null);
    Task<string> GenerateNextInvoiceNumberAsync();
}
