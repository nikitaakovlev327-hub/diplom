using ClosedXML.Excel;
using Domain.Reports;
using Domain.Services.ExportReports;
using Domain.Services.Reports;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tools;

namespace Service.ExportReports;

public class ReportsExportService : IReportsExportService
{
    private readonly IReportsRepository _reportsRepository;

    public ReportsExportService(IReportsRepository reportsRepository)
    {
        _reportsRepository = reportsRepository;
    }

    public async Task<Result> ExportAllAsync(DateTime dateFrom, DateTime dateTo, string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return Result.Failure("Не выбран путь сохранения файла.");

        if (dateFrom > dateTo)
            return Result.Failure("Дата начала не может быть больше даты окончания.");

        List<BalanceReportItem> balances = await _reportsRepository.GetBalancesAsync();
        List<BalanceReportItem> lowBalances = await _reportsRepository.GetLowBalancesAsync();
        List<OperationReportItem> operations = await _reportsRepository.GetOperationsAsync(dateFrom, dateTo);
        List<RequestReportItem> requests = await _reportsRepository.GetRequestsAsync(dateFrom, dateTo);

        using XLWorkbook workbook = new();

        CreateBalancesSheet(workbook, "Остатки", balances);
        CreateBalancesSheet(workbook, "Низкие остатки", lowBalances);
        CreateOperationsSheet(workbook, "Операции", operations);
        CreateRequestsSheet(workbook, "Заявки", requests);

        workbook.SaveAs(filePath);

        return Result.Success();
    }

    private static void CreateBalancesSheet(
        XLWorkbook workbook,
        string sheetName,
        List<BalanceReportItem> items)
    {
        IXLWorksheet ws = workbook.Worksheets.Add(sheetName);

        string[] headers =
        [
            "Склад",
            "Подразделение",
            "Категория",
            "Оборудование",
            "Ед. изм.",
            "Количество",
            "Мин. остаток",
            "Цена",
            "Сумма",
            "Статус"
        ];

        WriteHeaders(ws, headers);

        int row = 2;

        foreach (BalanceReportItem item in items)
        {
            ws.Cell(row, 1).Value = item.WarehouseName;
            ws.Cell(row, 2).Value = item.DepartmentName;
            ws.Cell(row, 3).Value = item.CategoryName;
            ws.Cell(row, 4).Value = item.EquipmentItemName;
            ws.Cell(row, 5).Value = item.Unit;
            ws.Cell(row, 6).Value = item.Quantity;
            ws.Cell(row, 7).Value = item.MinQuantity;
            ws.Cell(row, 8).Value = item.Price;
            ws.Cell(row, 9).Value = item.TotalPrice;
            ws.Cell(row, 10).Value = item.StatusText;

            row++;
        }

        FormatSheet(ws, headers.Length);
    }

    private static void CreateOperationsSheet(
        XLWorkbook workbook,
        string sheetName,
        List<OperationReportItem> items)
    {
        IXLWorksheet ws = workbook.Worksheets.Add(sheetName);

        string[] headers =
        [
            "Номер",
            "Тип",
            "Дата",
            "Со склада",
            "На склад",
            "Поставщик",
            "Оборудование",
            "Количество",
            "Сумма",
            "Пользователь"
        ];

        WriteHeaders(ws, headers);

        int row = 2;

        foreach (OperationReportItem item in items)
        {
            ws.Cell(row, 1).Value = item.OperationNumber;
            ws.Cell(row, 2).Value = item.OperationTypeName;
            ws.Cell(row, 3).Value = item.OperationDate;
            ws.Cell(row, 4).Value = item.FromWarehouseName;
            ws.Cell(row, 5).Value = item.ToWarehouseName;
            ws.Cell(row, 6).Value = item.SupplierName;
            ws.Cell(row, 7).Value = item.EquipmentItemsText;
            ws.Cell(row, 8).Value = item.TotalQuantity;
            ws.Cell(row, 9).Value = item.TotalAmount;
            ws.Cell(row, 10).Value = item.UserFullName;

            row++;
        }

        ws.Column(3).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";

        FormatSheet(ws, headers.Length);
    }

    private static void CreateRequestsSheet(
        XLWorkbook workbook,
        string sheetName,
        List<RequestReportItem> items)
    {
        IXLWorksheet ws = workbook.Worksheets.Add(sheetName);

        string[] headers =
        [
            "Номер",
            "Статус",
            "Пользователь",
            "Подразделение",
            "Склад",
            "Оборудование",
            "Количество",
            "Дата",
            "Комментарий",
            "Причина отклонения"
        ];

        WriteHeaders(ws, headers);

        int row = 2;

        foreach (RequestReportItem item in items)
        {
            ws.Cell(row, 1).Value = item.RequestNumber;
            ws.Cell(row, 2).Value = item.StatusName;
            ws.Cell(row, 3).Value = item.UserFullName;
            ws.Cell(row, 4).Value = item.DepartmentName;
            ws.Cell(row, 5).Value = item.WarehouseName;
            ws.Cell(row, 6).Value = item.EquipmentItemsText;
            ws.Cell(row, 7).Value = item.TotalQuantity;
            ws.Cell(row, 8).Value = item.CreatedDateTime;
            ws.Cell(row, 9).Value = item.Comment;
            ws.Cell(row, 10).Value = item.RejectReason;

            row++;
        }

        ws.Column(8).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";

        FormatSheet(ws, headers.Length);
    }

    private static void WriteHeaders(IXLWorksheet ws, string[] headers)
    {
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cell(1, i + 1).Value = headers[i];
        }

        IXLRange headerRange = ws.Range(1, 1, 1, headers.Length);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
    }

    private static void FormatSheet(IXLWorksheet ws, int columnsCount)
    {
        ws.RangeUsed()?.SetAutoFilter();

        ws.Columns().AdjustToContents();

        for (int i = 1; i <= columnsCount; i++)
        {
            ws.Column(i).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        }

        ws.SheetView.FreezeRows(1);
    }
}
