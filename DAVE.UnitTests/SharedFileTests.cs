using System.IO.Compression;
using System.Text;
using DAVE.Models;

namespace DAVE.UnitTests;

/// <summary>
/// A sheet someone else has open must still be read. Excel holds the file it has open, and the
/// headless checker can be run on the same file twice at once (this year's sheet and, in another
/// run, last year's), so DAVE has to open the file for reading without asking for it alone.
/// </summary>
public class SharedFileTests
{
    public SharedFileTests()
    {
        // As the app and the CLI do at start: ExcelDataReader needs the code pages.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    [Theory]
    [InlineData(FileAccess.Read, FileShare.Read)]           // another reader, such as a second run
    [InlineData(FileAccess.ReadWrite, FileShare.Read)]      // a program editing it, as Excel does
    public void ASheetSomeoneElseHasOpen_IsStillRead(FileAccess theirAccess, FileShare theyShare)
    {
        var path = MinimalWorkbook();
        try
        {
            Assert.True(new DataCaptureSpreadsheet(path).IsValid);

            using (File.Open(path, FileMode.Open, theirAccess, theyShare))
            {
                Assert.True(new DataCaptureSpreadsheet(path).IsValid);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    /// <summary>The smallest workbook DAVE takes for a Data Capture Sheet: the sheet and its title.</summary>
    private static string MinimalWorkbook()
    {
        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.xlsx");
        using var zip = ZipFile.Open(path, ZipArchiveMode.Create);
        void Add(string name, string xml)
        {
            using var writer = new StreamWriter(zip.CreateEntry(name).Open(), new UTF8Encoding(false));
            writer.Write(xml);
        }

        Add("[Content_Types].xml",
            """<?xml version="1.0" encoding="UTF-8"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>""");
        Add("_rels/.rels",
            """<?xml version="1.0" encoding="UTF-8"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
        Add("xl/workbook.xml",
            """<?xml version="1.0" encoding="UTF-8"?><workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Data capture sheet" sheetId="1" r:id="rId1"/></sheets></workbook>""");
        Add("xl/_rels/workbook.xml.rels",
            """<?xml version="1.0" encoding="UTF-8"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>""");
        Add("xl/worksheets/sheet1.xml",
            """<?xml version="1.0" encoding="UTF-8"?><worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main"><sheetData><row r="1"><c r="A1" t="inlineStr"><is><t>Food Loss and Waste Data Capture Sheet</t></is></c></row></sheetData></worksheet>""");
        return path;
    }
}
