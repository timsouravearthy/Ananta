using iText.IO.Font;
using iText.Kernel.Font;
using iText.Layout;
using iText.Layout.Element;
//using iTextSharp.text;
//using iTextSharp.text.pdf;

namespace Anantaa.Utils.Constants
{
    class PDFConstants
    {
        //public static readonly PdfFont fontArial = PdfFontFactory.CreateFont(System.Web.HttpContext.Current.Server.MapPath("~/font/Arial.ttf"), PdfEncodings.IDENTITY_H, true);
        //public static readonly Style NORMAL_ARIAL_FONT = new Style().SetFont(fontArial).SetFontSize(8);
        //public static readonly Style SMALL_ARIAL_FONT = new Style().SetFont(fontArial).SetFontSize(7);
        //public static readonly Style Bold_ARIAL_FONT = new Style().SetFont(fontArial).SetFontSize(8).SetBold();
        //public static readonly Style Bold_UNDERLINE_ARIAL_FONT = new Style().SetFont(fontArial).SetFontSize(9).SetBold().SetUnderline(1, -3);
       
        public static readonly float BORDER_WIDTH = 0.5f;

        public static readonly float SLNO_COLUMN_WIDTH_50 = 30f;
        public static readonly float HSN_COLUMN_WIDTH_100 = 100f;
        public static readonly float QTY_COLUMN_WIDTH_100 = 100f;
        public static readonly float RATE_COLUMN_WIDTH_80 = 80f;
        public static readonly float Size_COLUMN_WIDTH_100 = 100f;
        public static readonly float AMOUNT_COLUMN_WIDTH_130 = 130f;
        public static readonly float IMAGE_WIDTH = 300;

        public static readonly float BASE_FONT_SIZE = 8;
        public static readonly float BASE_FONT_SMALL_SIZE = 7;


        public const string TXT_S_NO = "S. No.";
        public const string TXT_QTY = "Quantity";
        public const string TXT_RATE = "Rate";
        public const string TXT_AMOUNT = "Amount";
        public const string POWERED_BY = "Powered by Help Sales";

        public static PdfFont BaseFont
        {
            get
            {
                return PdfFontFactory.CreateFont(System.Web.HttpContext.Current.Server.MapPath("~/Theme/font/Arial.ttf"), PdfEncodings.IDENTITY_H, true);
            }
        }
        public static Style ArialFont
        {
            get
            {
                Style fontStyle = new Style();
                fontStyle.SetFont(BaseFont).SetFontSize(BASE_FONT_SIZE);

                return fontStyle;
            }
        }
        public static Style ArialFontSmall
        {
            get
            {
                Style fontStyle = new Style();
                fontStyle.SetFont(BaseFont).SetFontSize(BASE_FONT_SMALL_SIZE);

                return fontStyle;
            }
        }
        public static Style ArialFontBold
        {
            get
            {
                Style fontStyle = new Style();
                fontStyle.SetFont(BaseFont).SetFontSize(BASE_FONT_SIZE).SetBold();

                return fontStyle;
            }
        }
        public static Style HeadingFont
        {
            get
            {
                Style fontStyle = new Style();
                fontStyle.SetFont(BaseFont).SetFontSize(9).SetBold().SetUnderline(1, -3);

                return fontStyle;
            }
        }
    }

    //public class PDFBorder
    //{
    //    public float Top { get; set; }
    //    public float Right { get; set; }
    //    public float Bottom { get; set; }
    //    public float Left { get; set; }
    //    public BaseColor Color { get; set; }
    //    public static PDFBorder NoBorders(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0,
    //            Bottom = 0,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder AllBorders(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0.5f,
    //            Bottom = 0.5f,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder OnlyTopBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0,
    //            Bottom = 0,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder OnlyBottomBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0,
    //            Bottom = 0.5f,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder OnlyLeftBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0,
    //            Bottom = 0,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder OnlyRightBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0.5f,
    //            Bottom = 0,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder TopRightBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0.5f,
    //            Bottom = 0,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder LeftRightBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0.5f,
    //            Bottom = 0,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder TopLeftBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0,
    //            Bottom = 0,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder TopBottomBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0,
    //            Bottom = 0.5f,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder RightBottomBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0.5f,
    //            Bottom = 0.5f,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder BottomLeftBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0,
    //            Bottom = 0.5f,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder TopRightBottomBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0.5f,
    //            Bottom = 0.5f,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder TopRightLeftBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0.5f,
    //            Bottom = 0,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder RightBottomLeftBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0.5f,
    //            Bottom = 0.5f,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder NoLeftRightBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0.5f,
    //            Right = 0,
    //            Bottom = 0.5f,
    //            Left = 0,
    //            Color = color
    //        };
    //    }
    //    public static PDFBorder NoTopBottomBorder(BaseColor color)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = 0,
    //            Right = 0.5f,
    //            Bottom = 0,
    //            Left = 0.5f,
    //            Color = color
    //        };
    //    }
    //    //public static PDFBorder NoTopRightBorder(BaseColor color)
    //    //{
    //    //    return new PDFBorder()
    //    //    {
    //    //        Top = 0,
    //    //        Right = 0,
    //    //        Color = color
    //    //    };
    //    //}
    //    public static PDFBorder CustomBorder(BaseColor color, float top, float right, float bottom, float left)
    //    {
    //        return new PDFBorder()
    //        {
    //            Top = top,
    //            Right = right,
    //            Bottom = bottom,
    //            Left = left,
    //            Color = color
    //        };
    //    }
    //}


    public enum PDFBorder
    {
        NoBorder,
        LeftRightBorder,
        TopBottomBorder,
        AllBorder,
        OnlyLeftBorder,
        OnlyRightBorder,
        OnlyBottomBorder,
        LeftBottomBorder,
        BottomRightBorder,
        LeftRightBottomBorder,
        LeftRightTopBorder,
        LeftTopBorder,
        RightTopBorder
    }


    //public class PDFTable
    //{
    //    internal static PdfPTable SingleColumn
    //    {
    //        get
    //        {

    //            PdfPTable table = new PdfPTable(1);
    //            table.WidthPercentage = 100;
    //            table.SetWidths(new float[] { 100 });
    //            //table.DefaultCell.Border = Rectangle.NO_BORDER;
    //            return table;
    //        }
    //    }
    //    internal static PdfPTable DualColumns
    //    {
    //        get
    //        {
    //            PdfPTable table = new PdfPTable(2);
    //            table.WidthPercentage = 100;
    //            table.SetWidths(new float[] { 50, 50 });
    //            return table;
    //        }
    //    }

    //    internal static PdfPTable CustomColumns(int numColumns, float tableWidth, float[] columnWidths)
    //    {
    //        PdfPTable table = new PdfPTable(numColumns);
    //        table.WidthPercentage = tableWidth;
    //        table.SetWidths(columnWidths);
    //        return table;
    //    }

    //}

    public class PDFTable
    {
        internal static Table SingleColumn
        {
            get
            {
                return new Table(new float[] { 1000f });
            }
        }
        internal static Table DualColumns
        {
            get
            {
                return new Table(new float[] { 500f, 500f });
            }
        }

        internal static Table CustomColumns(float[] columnWidths)
        {
            return new Table(columnWidths);
        }
    }

}
