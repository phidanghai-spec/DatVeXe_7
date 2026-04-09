using OfficeOpenXml;
using System.IO;

class Program {
    static void Main() {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        string FilePath = @"d:\Bảo đảm chất lượng phần mềm\DatVeXe_7\DatVeXe\DatVeXe\DatVeXe.Tests\NhomD01_TCs.xlsx";

        if (File.Exists(FilePath)) { File.Delete(FilePath); }

        using (var package = new ExcelPackage()) {
            var ws = package.Workbook.Worksheets.Add("Sheet1");

            ws.Cells["A1"].Value = "STT";
            ws.Cells["B1"].Value = "Test ID";
            ws.Cells["F1"].Value = "Data";
            ws.Cells["H1"].Value = "Result";
            ws.Cells["I1"].Value = "Status";
            ws.Cells["J1"].Value = "Screenshot";

            ws.Cells["A2"].Value = 1;
            ws.Cells["B2"].Value = "TC_User_01";
            ws.Cells["F2"].Value = "fullname: User Excel\nphone: 0999888888\nemail: tmp22@gmail.com\naddress: Binh Duong\nusername: excel99";

            ws.Cells["A3"].Value = 2;
            ws.Cells["B3"].Value = "TC_Trip_01";
            ws.Cells["F3"].Value = "gia: 200000\nsoluongghe: 50\ngiokhoihanh: 2026-10-10T14:00\nidtuyenxe: 1\ngiaupdate: 250000";

            ws.Cells["A4"].Value = 3;
            ws.Cells["B4"].Value = "TC_Route_01";
            ws.Cells["F4"].Value = "diemdau: Ha Noi\ndiemcuoi: Da Nang\nkhoangcach: 800";

            ws.Cells["A5"].Value = 4;
            ws.Cells["B5"].Value = "TC_Integration_01";
            ws.Cells["F5"].Value = "gia: 180000\nsoluongghe: 45\ngiokhoihanh: 2026-11-15T08:00\nusername: excel99\npassword: password123";

            package.SaveAs(new FileInfo(FilePath));
        }
        System.Console.WriteLine("Created NhomD01_TCs.xlsx successfully!");
    }
}
