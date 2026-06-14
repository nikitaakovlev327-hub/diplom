using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Domain.Services.ExportReports;

public interface IReportsExportService
{
    Task<Result> ExportAllAsync(DateTime dateFrom, DateTime dateTo, string filePath);
}
