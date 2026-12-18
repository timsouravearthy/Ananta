using System;
using System.Text;
using iText.Kernel.Font;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.IO.Font;
using iText.Layout.Borders;
using Anantaa.Utils.Constants;
using iText.IO.Image;

namespace Anantaa.Utils
{
    public class PdfUtility
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="normalFont"></param>
        /// <param name="boldFont"></param>
        /// <returns></returns>
        internal static Table GetCompanyCell(Style normalFont, Style boldFont)
        {
            Table table = PDFTable.DualColumns;
            Paragraph companyDetails = GetEntityParagraph(string.Empty,"CompanyName", "CurrentCompany.CompanyAddress", String.Empty, String.Empty, normalFont, boldFont);
            table.AddCell(new Cell().Add(companyDetails).AddStyle(normalFont));
            return table;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="name">Provide the Name</param>
        /// <param name="address"></param>
        /// <param name="mobileNo"></param>
        /// <param name="gst"></param>
        /// <param name="normalFont"></param>
        /// <param name="boldFont"></param>
        /// <param name="showTo"></param>
        /// <returns></returns>
       // internal static Paragraph GetEntityParagraph(string name, string address, string mobileNo, string gst, Style normalFont, Style boldFont, bool showTo = true)
        internal static Paragraph GetEntityParagraph(string prefix, string name, string address, string mobileNo, string gst, Style normalFont, Style boldFont)
        {
            Text textName;
            StringBuilder finalAddress = new StringBuilder();

            if (!String.IsNullOrEmpty(address))
                finalAddress.Append("\n" + address);

            if (!String.IsNullOrEmpty(mobileNo))
                finalAddress.Append("\nMobile : " + mobileNo);

            if (!String.IsNullOrEmpty(gst))
                finalAddress.Append("\nGSTIN/UIN : " + gst);

            if (!String.IsNullOrEmpty(prefix))
                textName = new Text(prefix + ", \n" + name).AddStyle(boldFont);
            else
                textName = new Text(name).AddStyle(boldFont);

            Text textAddress = new Text(finalAddress.ToString()).AddStyle(normalFont);

            return new Paragraph().Add(textName).Add(textAddress);
        }

        internal static Paragraph GetKeyValueParagraphSingleLine(string key, string value)
        {
            return new Paragraph(String.Format("{0} :  {1}", key, value == "" ? "" : value));
        }

        internal static Paragraph GetKeyValueParagraphBlankSingleline(string key, string value)
        {
            return new Paragraph(String.Format("{0} {1}", key, value == "" ? "" : value));
        }

        internal static Paragraph GetKeyValueParagraph(string key, string value)
        {
            return new Paragraph(String.Format("{0} : \n {1}", key, value == "" ? "\n" : value));
        }
        internal static string GetPrice(decimal? val)
        {
            string result = val != null && val != 0 ? String.Format("{0:n}", val) : "";
            //return result != "" ? "₹" + " " + result : "";
            return result != "" ? "" + " " + result : "";
        }
        internal static Cell GetCell(string text, Style style, PDFBorder border, TextAlignment textAlignment, int rowSpan, int colSpan)
        {
            return GetCell(new Paragraph(text), style, border, textAlignment, rowSpan, colSpan);
        }
        internal static Cell GetCell(Paragraph paragraph, Style style, PDFBorder border, TextAlignment textAlignment, int rowSpan, int colSpan)
        {
            float borderWidth = PDFConstants.BORDER_WIDTH;
            Cell cell = new Cell(rowSpan, colSpan).Add(paragraph).AddStyle(style).SetBorder(Border.NO_BORDER).SetTextAlignment(textAlignment);

            switch (border)
            {
                case PDFBorder.AllBorder:
                    cell.SetBorderTop(new SolidBorder(borderWidth)).SetBorderRight(new SolidBorder(borderWidth)).SetBorderBottom(new SolidBorder(borderWidth)).SetBorderLeft(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.LeftRightBorder:
                    cell.SetBorderLeft(new SolidBorder(borderWidth)).SetBorderRight(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.TopBottomBorder:
                    cell.SetBorderTop(new SolidBorder(borderWidth)).SetBorderBottom(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.OnlyLeftBorder:
                    cell.SetBorderLeft(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.OnlyRightBorder:
                    cell.SetBorderRight(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.OnlyBottomBorder:
                    cell.SetBorderBottom(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.LeftBottomBorder:
                    cell.SetBorderLeft(new SolidBorder(borderWidth)).SetBorderBottom(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.BottomRightBorder:
                    cell.SetBorderRight(new SolidBorder(borderWidth)).SetBorderBottom(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.LeftRightBottomBorder:
                    cell.SetBorderLeft(new SolidBorder(borderWidth)).SetBorderRight(new SolidBorder(borderWidth)).SetBorderBottom(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.LeftRightTopBorder:
                    cell.SetBorderLeft(new SolidBorder(borderWidth)).SetBorderRight(new SolidBorder(borderWidth)).SetBorderTop(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.LeftTopBorder:
                    cell.SetBorderLeft(new SolidBorder(borderWidth)).SetBorderTop(new SolidBorder(borderWidth));
                    break;
                case PDFBorder.RightTopBorder:
                    cell.SetBorderRight(new SolidBorder(borderWidth)).SetBorderTop(new SolidBorder(borderWidth));
                    break;
            }
            return cell;
        }
        internal static void AddHeaderCell(Table table, string text, Style style,
                                   PDFBorder border = PDFBorder.NoBorder, TextAlignment textAlignment = TextAlignment.CENTER,
                                   int rowSpan = 1, int colSpan = 1)
        {
            table.AddCell(GetCell(new Paragraph(text), style, border, textAlignment, rowSpan, colSpan)).SetMarginBottom(5);
        }

        internal static void AddCell(Table table, string text, Style style,
                                    PDFBorder border = PDFBorder.NoBorder, TextAlignment textAlignment = TextAlignment.LEFT,
                                    int rowSpan = 1, int colSpan = 1)
        {
            AddCell(table, new Paragraph(text), style, border, textAlignment, rowSpan, colSpan);
        }

        internal static void AddCell(Table table, Paragraph paragraph, Style style,
                                    PDFBorder border = PDFBorder.NoBorder, TextAlignment textAlignment = TextAlignment.LEFT,
                                    int rowSpan = 1, int colSpan = 1)
        {
            table.AddCell(GetCell(paragraph, style, border, textAlignment, rowSpan, colSpan));
        }

        internal static Table AddFooterCell(string type)
        {
            Table table = PDFTable.DualColumns;
            Style smallFont = PDFConstants.ArialFontSmall;
            //AddCell(table, "", smallFont, PDFBorder.LeftRightBorder, TextAlignment.RIGHT);
            //AddCell(table, "For " + "CompanyName" + "\n\n", smallFont, PDFBorder.OnlyRightBorder, TextAlignment.RIGHT);
            //AddCell(table, type, smallFont, PDFBorder.LeftRightBottomBorder, TextAlignment.RIGHT);
            //AddCell(table, "Signature", smallFont, PDFBorder.BottomRightBorder, TextAlignment.RIGHT);
            AddCell(table, "", smallFont, PDFBorder.LeftRightBorder, TextAlignment.RIGHT);
            AddCell(table, "For " + "CompanyName" + "\n\n", smallFont, PDFBorder.OnlyRightBorder, TextAlignment.RIGHT);
            AddCell(table, type, smallFont, PDFBorder.LeftRightBottomBorder, TextAlignment.LEFT);
            AddCell(table, "Signature", smallFont, PDFBorder.BottomRightBorder, TextAlignment.RIGHT);

            return table;
        }
        internal static Table GetPoweredByText()
        {
            var table = PDFTable.SingleColumn;
            PdfFont fontArial = PdfFontFactory.CreateFont(System.Web.HttpContext.Current.Server.MapPath("~/font/Arial.ttf"), PdfEncodings.IDENTITY_H, true);
            Style SMALL_ARIAL_FONT = new Style();
            SMALL_ARIAL_FONT.SetFont(fontArial).SetFontSize(7);
            AddCell(table, new Paragraph(PDFConstants.POWERED_BY), SMALL_ARIAL_FONT, PDFBorder.NoBorder);
            return table;
        }
        internal static Image GetImage(string path)
        {
            //if (path == null)
            //{
            //    //path = System.Web.HttpContext.Current.Server.MapPath("/images/NoImg.jpg");
                path = System.Web.HttpContext.Current.Server.MapPath(path);
            //}
            if ((path != null) && (!System.IO.File.Exists(path)))
            {
                path = System.Web.HttpContext.Current.Server.MapPath("/theme/images/NoImg.jpg");
            }
            Image image = new Image(ImageDataFactory.Create(path)).SetWidth(UnitValue.CreatePercentValue(PDFConstants.IMAGE_WIDTH)).SetAutoScale(true);
            return image;
        }
    }
}
