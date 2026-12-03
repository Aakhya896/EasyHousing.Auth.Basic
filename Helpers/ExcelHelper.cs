using ClosedXML.Excel;
using EasyHousing.Auth.Basic.Models;

namespace EasyHousing.Auth.Basic.Helpers;

public static class ExcelHelper
{
    private const string FileName = "Users.xlsx";

    public static void CreateFile()
    {
        if (!File.Exists(FileName))
        {
            using var workbook = new XLWorkbook();

            var sheet =
                workbook.Worksheets.Add("Users");

            sheet.Cell(1, 1).Value = "Name";
            sheet.Cell(1, 2).Value = "Email";

            sheet.Cell(1, 3).Value = "Password";

            sheet.Cell(1, 4).Value = "Role";


            workbook.SaveAs(FileName);
        }
    }

    public static void SaveUser(User user)
    {
        using var workbook =
            new XLWorkbook(FileName);

        var sheet =
            workbook.Worksheet("Users");

        var lastRow =
            sheet.LastRowUsed()?.RowNumber() ?? 1;

        sheet.Cell(lastRow + 1, 1)
             .Value = user.Name;

        sheet.Cell(lastRow + 1, 2)
             .Value = user.Email;

        sheet.Cell(lastRow + 1, 3)
             .Value = user.Password;
        sheet.Cell(lastRow + 1, 4)
.Value = user.Role;


        workbook.Save();
    }


    public static bool ValidateUser(
    string email,
    string password)
    {
        using var workbook =
            new XLWorkbook(FileName);

        var sheet =
            workbook.Worksheet("Users");

        var rows =
            sheet.RowsUsed().Skip(1);

        foreach (var row in rows)
        {
            string storedEmail =
                row.Cell(2).GetString().Trim();

            string storedPassword =
                row.Cell(3).GetString().Trim();

            if (
                storedEmail.Equals(
                    email.Trim(),
                    StringComparison.OrdinalIgnoreCase)
                &&
                storedPassword == password.Trim()
               )
            {
                return true;
            }
        }

        return false;
    }

public static string GetUserRole(string email)
{
    using var workbook = new XLWorkbook(FileName);

    var sheet = workbook.Worksheet("Users");

    var rows = sheet.RowsUsed().Skip(1);

    foreach (var row in rows)
    {
        string storedEmail = row.Cell(2).GetString().Trim();

        if (storedEmail.Equals(
                email.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            return row.Cell(4).GetString();
        }
    }

    return "User";
}
}
