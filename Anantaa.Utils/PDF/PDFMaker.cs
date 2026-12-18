using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Ananta.Models;
using iText.Layout.Borders;
using Anantaa.Utils.Constants;


namespace Anantaa.Utils.PDF
{
    public class PDFMaker
    {
        /*public static MemoryStream QuotationPrint(List<GetQuotationCoverLetter_Result> data)
        {
            byte[] pdfBytes;
            using (var stream = new MemoryStream())
            using (var wri = new PdfWriter(stream))
            using (var pdf = new PdfDocument(wri))
            using (var doc = new iText.Layout.Document(pdf, PageSize.A4))
            {
                doc.SetTopMargin(10);
                Style normalFont = PDFConstants.ArialFont;
                Style boldFont = PDFConstants.ArialFontBold;
                Style headingFont = PDFConstants.HeadingFont;
                Style smallFont = PDFConstants.ArialFontSmall;

                Table tableHeader = PDFTable.SingleColumn;
                PdfUtility.AddHeaderCell(tableHeader, "Q U O T A T I O N" + "\n", headingFont);


                Table tableBody = PDFTable.DualColumns;

                if (data[0].Header != null)
                {
                    PdfUtility.AddCell(tableBody, new Paragraph().Add(PdfUtility.GetImage(data[0].Header).SetWidth(UnitValue.CreatePercentValue(50)).SetAutoScale(true)), normalFont, PDFBorder.LeftRightTopBorder, TextAlignment.CENTER, 1, 2);
                }
                else
                {
                    PdfUtility.AddCell(tableBody, new Paragraph().Add(PdfUtility.GetImage("/theme/images/NoImg.jpg").SetWidth(UnitValue.CreatePercentValue(50)).SetAutoScale(true)), normalFont, PDFBorder.LeftRightTopBorder, TextAlignment.CENTER, 1, 2);
                }

                Table tableintro = PDFTable.SingleColumn;
                //PdfUtility.AddCell(tableintro, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableintro, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Introduction"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableintro, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                Table tablecustomernm = PDFTable.SingleColumn;
                PdfUtility.AddCell(tablecustomernm, PdfUtility.GetKeyValueParagraphSingleLine("CUSTOMER NAME", data[0].CustomerName.ToString()), boldFont, PDFBorder.LeftRightTopBorder);

                Table tableIntro_Image = PDFTable.DualColumns;
                //if (data[0].Header != null)
                //{
                PdfUtility.AddCell(tableIntro_Image, new Paragraph().Add(PdfUtility.GetImage("/theme/images/intropage_img.jpg").SetWidth(UnitValue.CreatePercentValue(200)).SetAutoScale(true)), normalFont, PDFBorder.AllBorder, TextAlignment.CENTER, 1, 2);

                //}
                //else
                //{
                //    PdfUtility.AddCell(tableBody, new Paragraph().Add(PdfUtility.GetImage("/images/NoImg.jpg").SetWidth(UnitValue.CreatePercentValue(200)).SetAutoScale(true)), normalFont, PDFBorder.LeftRightTopBorder, TextAlignment.CENTER, 1, 2);
                //}

                doc.Add(tableHeader);
                doc.Add(tableintro);
                doc.Add(tableBody);
                doc.Add(tablecustomernm);
                doc.Add(tableIntro_Image);

                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

                Table tablesection = PDFTable.SingleColumn;
                PdfUtility.AddCell(tablesection, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tablesection, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Content"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tablesection, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                Table tableSectionDetails = PDFTable.SingleColumn;
                PdfUtility.AddCell(tableSectionDetails, PdfUtility.GetKeyValueParagraphSingleLine("SECTION 1.", "Cover Letter"), normalFont, PDFBorder.LeftRightTopBorder);
                PdfUtility.AddCell(tableSectionDetails, PdfUtility.GetKeyValueParagraphSingleLine("SECTION 2.", "Detailed Price Offer"), normalFont, PDFBorder.LeftRightBorder);
                PdfUtility.AddCell(tableSectionDetails, PdfUtility.GetKeyValueParagraphSingleLine("SECTION 3.", "Technical Details"), normalFont, PDFBorder.LeftRightBorder);
                PdfUtility.AddCell(tableSectionDetails, PdfUtility.GetKeyValueParagraphSingleLine("SECTION 4.", "Commercial Terms & Conditions"), normalFont, PDFBorder.LeftRightBorder);
                PdfUtility.AddCell(tableSectionDetails, PdfUtility.GetKeyValueParagraphSingleLine("SECTION 5.", "Standard Conditions of Sale"), normalFont, PDFBorder.LeftRightBorder);
                PdfUtility.AddCell(tableSectionDetails, PdfUtility.GetKeyValueParagraphSingleLine("SECTION 6.", "Techno/Commercial"), normalFont, PDFBorder.LeftRightBottomBorder);

                doc.Add(tablesection);
                doc.Add(tableBody);
                doc.Add(tableSectionDetails);


                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

                Table tablecoverletter = PDFTable.SingleColumn;
                PdfUtility.AddCell(tablecoverletter, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tablecoverletter, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Cover Letter"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tablecoverletter, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                Table tabledemo = PDFTable.DualColumns;
                Cell invoiceDetailsCell1 = new Cell();
                Table tableEnquiryDetails = PDFTable.SingleColumn;
                PdfUtility.AddCell(tableEnquiryDetails, PdfUtility.GetKeyValueParagraphSingleLine("ENQUIRY REF", data[0].EnquiryRef.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableEnquiryDetails, PdfUtility.GetKeyValueParagraphSingleLine("ENQUIRY DATE", data[0].EnquiryDate.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableEnquiryDetails, PdfUtility.GetKeyValueParagraphSingleLine("OFFER NO", data[0].OfferNo.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableEnquiryDetails, PdfUtility.GetKeyValueParagraphSingleLine("OFFER DATE", data[0].OfferDate.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableEnquiryDetails, PdfUtility.GetKeyValueParagraphSingleLine("TYPE", data[0].Type.ToString()), normalFont, PDFBorder.NoBorder);
                invoiceDetailsCell1.Add(tableEnquiryDetails);
                tabledemo.AddCell(new Cell(1, 1).Add(invoiceDetailsCell1).SetBorderBottom(new SolidBorder(0f)).SetBorderLeft(new SolidBorder(0)).SetBorderRight(new SolidBorder(0)));


                Cell invoiceDetailsCell = new Cell();
                Table tableCustomerDetails = PDFTable.SingleColumn;
                PdfUtility.AddCell(tableCustomerDetails, PdfUtility.GetKeyValueParagraphSingleLine("CUSTOMER NAME", data[0].CustomerName.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableCustomerDetails, PdfUtility.GetKeyValueParagraphSingleLine("CUSTOM ADDRESS", data[0].CustomerAddress.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableCustomerDetails, PdfUtility.GetKeyValueParagraphSingleLine("CONTACT PERSON", data[0].ContactPerson.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableCustomerDetails, PdfUtility.GetKeyValueParagraphSingleLine("PHONE", data[0].Phone.ToString()), normalFont, PDFBorder.NoBorder);
                PdfUtility.AddCell(tableCustomerDetails, PdfUtility.GetKeyValueParagraphSingleLine("EMAIL ID", data[0].Emailid.ToString()), normalFont, PDFBorder.NoBorder);
                invoiceDetailsCell.Add(tableCustomerDetails);
                tabledemo.AddCell(new Cell(1, 1).Add(invoiceDetailsCell).SetBorderBottom(new SolidBorder(0f)));

                AnantaEntities AnantaEntities = new AnantaEntities();
                Table tabledemo1 = PDFTable.SingleColumn;
                string decodeddata = System.Net.WebUtility.HtmlDecode(data[0].val);
                string finalDecodeddata = decodeddata.Replace("<br />", "");
                PdfUtility.AddCell(tabledemo1, PdfUtility.GetKeyValueParagraphBlankSingleline("", finalDecodeddata.ToString()), normalFont, PDFBorder.LeftRightBottomBorder);
                doc.Add(tablecoverletter);
                doc.Add(tableBody);
                doc.Add(tabledemo);
                doc.Add(tabledemo1);
                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));


                //Price Offer
                Table tabledemo2 = PDFTable.SingleColumn;
                PdfUtility.AddCell(tabledemo2, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo2, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo2, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                Table tableHeadingandData = PDFTable.CustomColumns(new float[] { PDFConstants.SLNO_COLUMN_WIDTH_50, 240f, 30f, 50f, PDFConstants.Size_COLUMN_WIDTH_100, 50f, 70f, 100f, 80f, 50f, 50f, 200f });
                PdfUtility.AddCell(tableHeadingandData, PDFConstants.TXT_S_NO, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Item", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Qty", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Currency", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Rate Per Unit", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Disc (%)", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Delivery", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Serial No", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Tag No", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Remarks", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Reference", normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tableHeadingandData, "Total", normalFont, PDFBorder.AllBorder, TextAlignment.RIGHT);
                #region Data
                var priceDT = AnantaEntities.GetQuotationPriceOffer(data[0].ID).ToList();
                int count = 1;
                string type = "";
                decimal? totalQty = 0;
                if (priceDT.Count > 0)
                {
                    foreach (var val in priceDT)
                    {
                        var qty = Convert.ToString(val.Qty);
                        var rpu = Convert.ToString(val.RatePerUnit);
                        var disc = "";
                        if (val.Discount != null)
                        {
                            disc = Convert.ToString(val.Discount);
                        }
                        var delivery = ((val.Qty * val.RatePerUnit) - ((Convert.ToDecimal((val.Qty * val.RatePerUnit)) * Convert.ToDecimal(val.Discount)) / 100));
                        PdfUtility.AddCell(tableHeadingandData, count.ToString(), normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        if (val.Customitem != null)
                        {
                            PdfUtility.AddCell(tableHeadingandData, val.Customitem, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        }
                        else
                        {
                            PdfUtility.AddCell(tableHeadingandData, val.Item, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        }
                        PdfUtility.AddCell(tableHeadingandData, qty, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, val.Currency, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, rpu, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, disc, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, val.Delivery, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, val.SerialNo, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, val.TagNo, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, val.Remarks, normalFont, PDFBorder.AllBorder, TextAlignment.CENTER);
                        PdfUtility.AddCell(tableHeadingandData, Convert.ToString(val.Reference), normalFont, PDFBorder.AllBorder, TextAlignment.RIGHT);
                        PdfUtility.AddCell(tableHeadingandData, Convert.ToString(delivery), normalFont, PDFBorder.AllBorder, TextAlignment.RIGHT);

                        count++;
                        totalQty += delivery;
                        type = val.Currency;
                    }
                }
                PdfUtility.AddCell(tableHeadingandData, "Total : " + NumberToWords.ConvertAmount(Convert.ToDecimal(totalQty), type), normalFont, PDFBorder.LeftBottomBorder, TextAlignment.LEFT, 1, 10);
                if (type == "INR")
                    PdfUtility.AddCell(tableHeadingandData, "₹" + PdfUtility.GetPrice(totalQty), normalFont, PDFBorder.BottomRightBorder, TextAlignment.RIGHT, 1, 2);
                if (type == "USD")
                    PdfUtility.AddCell(tableHeadingandData, "$" + PdfUtility.GetPrice(totalQty), normalFont, PDFBorder.BottomRightBorder, TextAlignment.RIGHT, 1, 2);
                if (type == "EUR")
                    PdfUtility.AddCell(tableHeadingandData, "€" + PdfUtility.GetPrice(totalQty), normalFont, PDFBorder.BottomRightBorder, TextAlignment.RIGHT, 1, 2);

                #endregion
                doc.Add(tabledemo2);
                doc.Add(tableBody);
                doc.Add(tableHeadingandData);

                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

                #region TechnicalDetail
                //Table tabledemo123 = PDFTable.DualColumns;
                //Cell invoiceDetailsCell11 = new Cell();

                Table tabledemo3 = PDFTable.SingleColumn;
                PdfUtility.AddCell(tabledemo3, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo3, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Technical Details"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo3, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                int quotationid = data[0].ID;
                Table tableTechnicalDetails = PDFTable.DualColumns;
                var quotationItems = AnantaEntities.GetQuotationTechnicalDetail(quotationid).ToList();
                var distinctQuotationItems = priceDT.Where(z => z.ItemID != null).Select(z => new { ID = z.ItemID, Reference = z.Reference }).ToList();
                int technicalDataValidRecordsCount = 0;
                int? countsn = 1;
                var quotationLineItems = AnantaEntities.QuotationItems.Where(z => z.QuotationID == quotationid && z.ItemID != null).OrderBy(z => z.Reference).ToList();
                if (quotationLineItems.Count > 0)
                {
                    foreach (var p in quotationLineItems)
                    {
                        int? itemdataID = Convert.ToInt32(p.ItemID);
                        var reference = p.Reference;
                        //var ref1 = p.Reference;
                        var technicalData1 = quotationItems.Where(z => z.ID == itemdataID).Select(m => m.Item).Distinct().ToList();
                        var itmname = "";
                        if (technicalData1.Count > 0)
                            itmname = technicalData1[0].ToString();
                        string value = String.Empty;
                        if (reference != null && reference != "")
                            value = countsn + ") " + reference + " : Item ";
                        else
                            value = countsn + ") " + "Item ";
                        PdfUtility.AddCell(tableTechnicalDetails, PdfUtility.GetKeyValueParagraphSingleLine(value, itmname), normalFont, PDFBorder.AllBorder, TextAlignment.LEFT, 1, 2);
                        var technicalData = quotationItems.Where(z => z.ID == itemdataID).Select(m => new { Property = m.Property, Value = m.Value }).Distinct().ToList();
                        foreach (var item in technicalData)
                        {
                            if (!String.IsNullOrEmpty(item.Value))
                            {
                                technicalDataValidRecordsCount++;
                                PdfUtility.AddCell(tableTechnicalDetails, item.Property, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                                PdfUtility.AddCell(tableTechnicalDetails, item.Value.ToString(), normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                            }
                        }
                        countsn++;
                    }
                    if (technicalDataValidRecordsCount == 0)
                        PdfUtility.AddCell(tableTechnicalDetails, "", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT, 1, 2);
                    PdfUtility.AddCell(tableTechnicalDetails, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), normalFont, PDFBorder.NoBorder); PdfUtility.AddCell(tableTechnicalDetails, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), normalFont, PDFBorder.NoBorder);
                    #endregion

                    doc.Add(tabledemo3);
                    doc.Add(tableBody);
                    doc.Add(tableTechnicalDetails);
                }
                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                
                #region Commercialterms
                Table tabledemo4 = PDFTable.SingleColumn;
                PdfUtility.AddCell(tabledemo4, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo4, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Commercial Terms and Conditions"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo4, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                var commercialdetails = AnantaEntities.CommercialTerms.Where(m => m.QuotationID == quotationid).FirstOrDefault();
                if (commercialdetails != null)
                {
                    Table tableCommercialTerms = PDFTable.CustomColumns(new float[] { 250f, 750f });
                    PdfUtility.AddCell(tableCommercialTerms, "Inco Term", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string inco = commercialdetails.IncoTerm ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, inco, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Freight", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string freig = commercialdetails.Freight ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, freig, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                   
                    PdfUtility.AddCell(tableCommercialTerms, "Insurance", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string insu = commercialdetails.Insurance ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, insu, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    
                    PdfUtility.AddCell(tableCommercialTerms, "Packing and Forwarding ( % )", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string pack = Convert.ToString(commercialdetails.Packing_and_Forwarding) ?? "";
                    PdfUtility.AddCell(tableCommercialTerms,pack, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);

                    PdfUtility.AddCell(tableCommercialTerms, "Offer Validity (# Days)", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string offervalid = Convert.ToString(commercialdetails.Offer_Validity) ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, offervalid, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Minimum Order Value (INR)", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string miniorder = Convert.ToString(commercialdetails.Minimum_Order_Value) ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, miniorder, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Payment Terms", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string payterm = "";
                    if (commercialdetails.Payment_Term != null)
                    {
                        payterm = commercialdetails.Payment_Term;
                    }
                    PdfUtility.AddCell(tableCommercialTerms, payterm, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "GST EXTRA ( % )", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string gst = Convert.ToString(commercialdetails.GST_EXTRA) ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, gst, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "INSPECTION", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string insep = commercialdetails.INSPECTION ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, insep, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Documentation", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string docu = commercialdetails.Documentation ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, docu, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Liquidated Damage", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string liqu = commercialdetails.Liquidated_Damage ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, liqu, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Bank Guarantee", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string bank = commercialdetails.Bank_Guarantee ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, bank, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, "Warranty", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    string war = commercialdetails.Warranty ?? "";
                    PdfUtility.AddCell(tableCommercialTerms, war, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);

                    doc.Add(tabledemo4);
                    doc.Add(tableBody);
                    doc.Add(tableCommercialTerms);
                }
                #endregion

                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));
                #region Conditionofsale
                Table tabledemo5 = PDFTable.SingleColumn;
                PdfUtility.AddCell(tabledemo5, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo5, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Standard Condition Of Sale"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo5, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo5, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);

                var saledata = AnantaEntities.UserPreferences.Where(m => m.Key == "QUOTATION_TnC").FirstOrDefault();

                if (saledata != null)
                {
                    Table tablesale = PDFTable.SingleColumn;
                    string decodedsaledata = System.Net.WebUtility.HtmlDecode(saledata.Val);
                    string finalDecodedsaledata = decodedsaledata.Replace("<br />", "");
                    string finalDecodedsaledata1 = finalDecodedsaledata.Replace("<li>", "");
                    string finalDecodedsaledata2 = finalDecodedsaledata1.Replace("</li>", "");
                    string finalDecodedsaledata3 = finalDecodedsaledata2.Replace("</ol>", "");
                    string finalDecodedsaledata4 = finalDecodedsaledata3.Replace("<ol>", "");
                    PdfUtility.AddCell(tablesale, PdfUtility.GetKeyValueParagraphBlankSingleline("", finalDecodedsaledata4.ToString()), normalFont, PDFBorder.AllBorder);

                    doc.Add(tabledemo5);
                    doc.Add(tableBody);
                    doc.Add(tablesale);

                }

                #endregion
                doc.Add(new AreaBreak(AreaBreakType.NEXT_PAGE));

				#region Techno/Commercial
				Table tabledemo6 = PDFTable.SingleColumn;
                PdfUtility.AddCell(tabledemo6, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo6, PdfUtility.GetKeyValueParagraphBlankSingleline("", "Techno Commercial"), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                PdfUtility.AddCell(tabledemo6, PdfUtility.GetKeyValueParagraphBlankSingleline("", ""), boldFont, PDFBorder.NoBorder, TextAlignment.CENTER);
                var quotationMaster = AnantaEntities.QuotationMasters.Where(m => m.ID == quotationid).FirstOrDefault();

                if (!String.IsNullOrEmpty(quotationMaster.TechnoCommercial))
                {
                    Table tableCommercialTerms = PDFTable.CustomColumns(new float[] { 150f, 850f });
                    PdfUtility.AddCell(tableCommercialTerms, "Techno Commerical Remarks", normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);
                    PdfUtility.AddCell(tableCommercialTerms, quotationMaster.TechnoCommercial, normalFont, PDFBorder.AllBorder, TextAlignment.LEFT);

                    doc.Add(tabledemo6);
                    doc.Add(tableBody);
                    doc.Add(tableCommercialTerms);
                }
                #endregion

                doc.Close();
                pdfBytes = stream.ToArray();
                return stream;
            }
        }*/

    }
    class NumberToWords
    {
        private static readonly String[] units = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen" };
        private static readonly String[] tens = { "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };
        public static String ConvertAmount(decimal amount, string type)
        {
            try
            {
                Int64 amount_int = (Int64)amount;
                Int64 amount_dec = (Int64)Math.Round((amount - (decimal)(amount_int)) * 100);
                if (amount_dec == 0)
                {
                    if (type == "INR")
                        return "Rs. " + Convert(amount_int) + " Only.";
                    if (type == "USD")
                        return "US Dollar (USD) " + Convert(amount_int) + " Only.";
                    if (type == "EUR")
                        return "Euro (EUR) " + Convert(amount_int) + " Only.";
                    //return "";
                }
                else
                {
                    if (type == "INR")
                        return "Rs. " + Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
                    if (type == "USD")
                        return "US Dollar (USD) " + Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
                    if (type == "EUR")
                        return "Euro (EUR) " + Convert(amount_int) + " Point " + Convert(amount_dec) + " Only.";
                }
            }
            catch (Exception)
            {
                // TODO: handle exception  
            }
            return "";
        }
        public static String Convert(Int64 i)
        {
            if (i < 20)
            {
                return units[i];
            }
            if (i < 100)
            {
                return tens[i / 10] + ((i % 10 > 0) ? " " + Convert(i % 10) : "");
            }
            if (i < 1000)
            {
                return units[i / 100] + " Hundred"
                        + ((i % 100 > 0) ? " And " + Convert(i % 100) : "");
            }
            if (i < 100000)
            {
                return Convert(i / 1000) + " Thousand "
                + ((i % 1000 > 0) ? " " + Convert(i % 1000) : "");
            }
            if (i < 10000000)
            {
                return Convert(i / 100000) + " Lakh "
                        + ((i % 100000 > 0) ? " " + Convert(i % 100000) : "");
            }
            if (i < 1000000000)
            {
                return Convert(i / 10000000) + " Crore "
                        + ((i % 10000000 > 0) ? " " + Convert(i % 10000000) : "");
            }
            return Convert(i / 1000000000) + " Arab "
                    + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
        }
    }
}
