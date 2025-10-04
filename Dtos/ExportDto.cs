using PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Drawing.Layout;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing.Layout.enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using PdfSharpCore.Fonts;
using System.Net;
using System.Globalization;
using HtmlAgilityPack;
using PdfSharpCore.Utils;
using saiapi.Controllers;
//using VetCV.HtmlRendererCore.PdfSharpCore;

namespace saiapi.Dtos;

public class GeneratePdf
{
    private TextFormatAlignment TAlignmentLeft = new TextFormatAlignment
    {
        Horizontal = XParagraphAlignment.Left,
        Vertical = XVerticalAlignment.Top
    };

    private XFont HeadingFont = new XFont("Verdana", 23, XFontStyle.Bold);
    private XFont BodyFont = new XFont("Verdana", 18, XFontStyle.Regular);
    private XFont FooterFont = new XFont("Verdana", 16, XFontStyle.Regular);


    internal MemoryStream GetSongPdf(List<SaiSongDto> songs, string eventName)
    {
        PdfDocument document = new PdfDocument();
        document.Info.Title = eventName;
        string wwwPath = HomeController.ImageRootPath;

        //AddMainPage(document, wwwPath, eve, center);

        List<BeforeDto> beforeDto = new List<BeforeDto>();
        Dictionary<string, string> beforeCodes = new BeforeAfterDto().GetBeforeItems;
        Dictionary<string, string> afterCodes = new BeforeAfterDto().GetAfterItems;
        List<AfterDto> afterDto = new List<AfterDto>();
        try
        {
            AddOM(document, wwwPath, 3, "Gayathri Chanting");
            AddGayathri(document, wwwPath, 3, "gayathri", "Sai Gayathri Chanting");
            AddGayathri(document, wwwPath, 3, "saigayathri", "Bhajans");
        }
        catch (Exception)
        {

        }

        for (int i = 0; i < songs.Count; i++)
        {
            // Page Options
            PdfPage pdfPage = document.AddPage();
            pdfPage.Size = PageSize.A4;
            pdfPage.Orientation = PageOrientation.Landscape;
            //pdfPage.Height = 842;//842
            //pdfPage.Width = 590;

            // Get an XGraphics object for drawing
            XGraphics graph = XGraphics.FromPdfPage(pdfPage);
            // Text format
            XStringFormat format = new XStringFormat();
            format.LineAlignment = XLineAlignment.Near;
            format.Alignment = XStringAlignment.Near;
            var tf = new XTextFormatter(graph);
            tf.Alignment = XParagraphAlignment.Left;
            TextFormatAlignment alignment = new TextFormatAlignment
            {
                Horizontal = XParagraphAlignment.Left,
                Vertical = XVerticalAlignment.Top
            };

            //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
            XFont fontTitle = new XFont("Verdana", 23, XFontStyle.Bold);
            XFont fontSongName = new XFont("Verdana", 18, XFontStyle.Bold);
            XFont fontParagraph = new XFont("Verdana", 20, XFontStyle.Bold);
            XFont fontFooter = new XFont("Verdana", 14, XFontStyle.Regular);
            XFont singerNameFont = new XFont("Verdana", 16, XFontStyle.Bold);

            // Row elements
            int el1_width = 80;
            int el2_width = 800;

            // page structure options
            double lineHeight = 20;
            int marginLeft = 20;
            int marginTop = 60;

            int el1_height = 40;
            int el2_height = 400;
            int rect1_height = 40;
            int rect2_height = 400;

            int interLine_X_1 = 2;
            int interLine_X_2 = 2 * interLine_X_1;

            int offSetX_1 = el1_width;
            int offSetX_2 = el1_width + el2_width;

            XSolidBrush rect_style1 = new XSolidBrush(XColors.WhiteSmoke);
            XSolidBrush rect_style2 = new XSolidBrush(XColors.Goldenrod);
            XSolidBrush rect_style3 = new XSolidBrush(XColors.White);

            double dist_Y = lineHeight;
            double dist_Y2 = dist_Y - 2;

            string scale = songs[i].Scale == "na" ? "" : " " + songs[i].Scale;

            graph.DrawRectangle(rect_style3, marginLeft, 20, el2_width, rect1_height);
            tf.DrawString("Sung By - " + songs[i].SungByName + " " + scale, HeadingFont, XBrushes.DarkGoldenrod,
                          new XRect(marginLeft + 5, 23, el2_width - 300, el1_height), alignment, XUnit.Zero);

            // header della G
            graph.DrawRectangle(rect_style2, marginLeft, marginTop, el2_width, rect1_height);
            tf.DrawString(songs[i].SongTitle, fontSongName, XBrushes.White,
                          new XRect(marginLeft + 10, marginTop + 8, el2_width, el1_height), alignment, XUnit.FromCentimeter(1));

            //graph.DrawRectangle(rect_style1, marginLeft, rect1_height + marginTop, el2_width, rect2_height);
            double y = 50;
            foreach (var line in songs[i].SongLyrics.Split('\n'))
            {
                tf.DrawString(line, fontParagraph, XBrushes.Black, new XRect(marginLeft + 20, y + marginTop + 10, el2_width - 40, el2_height), alignment, XUnit.FromCentimeter(2.5));
                y += lineHeight; // move down for next line
            }
            if ((i + 1) < songs.Count)
            {

                string scalenext = songs[i + 1].Scale == "" ? "" : " : " + songs[i + 1].Scale;
                graph.DrawRectangle(rect_style3, marginLeft, marginTop + rect2_height + marginTop, el2_width, rect1_height);
                tf.DrawString("Next Song: " + songs[i + 1].SongTitle + " - " + songs[i + 1].SungByName + " " + scalenext, FooterFont, XBrushes.Gray,
                              new XRect(marginLeft + 20, marginTop + rect2_height + marginTop + 10, el2_width - 40, el1_height), alignment, XUnit.FromCentimeter(2));
            }
            else
            {
                graph.DrawRectangle(rect_style3, marginLeft, marginTop + rect2_height + marginTop, el2_width, rect1_height);
                tf.DrawString("Next : Concluding Prayers ", FooterFont, XBrushes.Gray,
                              new XRect(marginLeft + 20, marginTop + rect2_height + marginTop + 10, el2_width - 40, el1_height), alignment, XUnit.FromCentimeter(2));
            }


            string logoPath = wwwPath + @"/lotusfeet.jpeg";
            XImage xImage = XImage.FromFile(logoPath);
            double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
            graph.DrawImage(xImage, new XRect(new XPoint(700, 20), new XSize(75, 64)));
            xImage.Dispose();

        }

        try
        {
            AddCommon(document, "omtatsat", wwwPath, "Silence");
            AddCommon(document, "silence", wwwPath, "Asathoma");
            AddCommon(document, "asathoma", wwwPath, "Aarthi Sanskrit");
            List<string> lyrics = AarthiLyricsSanskrit();
            AddAarthi(document, "aarthisanskrit", wwwPath, lyrics, "Aarthi English");
            lyrics = AarthiLyricsEnglish();
            AddAarthi(document, "aarthienglish", wwwPath, lyrics, "Multifaith");
            List<MultiFaithFormat> mlyrics = MultiFaith();
            AddMultiFaith(document, wwwPath, mlyrics, "Thought For the Day");
            AddCommon(document, "thoughtforday", wwwPath, "Vibhuthi");
            AddCommon(document, "vibhuthi", wwwPath, "");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        AddClosing(document, wwwPath);

        MemoryStream ms = new MemoryStream();
        document.Save(ms, false);
        byte[] buffer = new byte[ms.Length];
        ms.Seek(0, SeekOrigin.Begin);
        ms.Flush();
        ms.Read(buffer, 0, (int)ms.Length);
        ms.Position = 0;
        return ms;
    }

    private PdfDocument AddOM(PdfDocument document, string wwwPath, int times, string nextName)
    {
        PdfPage pdfPage = document.AddPage();
        pdfPage.Size = PageSize.A4;
        pdfPage.Orientation = PageOrientation.Landscape;

        // Get an XGraphics object for drawing
        XGraphics graph = XGraphics.FromPdfPage(pdfPage);

        // Text format
        XStringFormat format = new XStringFormat();
        format.LineAlignment = XLineAlignment.Near;
        format.Alignment = XStringAlignment.Near;
        var tf = new XTextFormatter(graph);

        //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
        XFont heading1Font = new XFont("Verdana", 36, XFontStyle.Bold);
        XFont footerFont = new XFont("Verdana", 14, XFontStyle.Regular);

        XSolidBrush rect_style3 = new XSolidBrush(XColors.White);

        graph.DrawRectangle(rect_style3, 440, 150, 300, 100);
        tf.DrawString("OM (" + times.ToString() + " times)", heading1Font, XBrushes.Black,
                      new XRect(440, 220, 300, 100), TAlignmentLeft, XUnit.FromCentimeter(2));


        graph.DrawRectangle(rect_style3, 50, 525, 500, 100);
        tf.DrawString(nextName, footerFont, XBrushes.SteelBlue,
                      new XRect(50, 525, 500, 100), TAlignmentLeft, XUnit.FromCentimeter(2));

        string SwamiPic = wwwPath + @"/sai-bliss.jpg";
        XImage xImage = XImage.FromFile(SwamiPic);
        double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
        graph.DrawImage(xImage, new XRect(new XPoint(20, 40), new XSize(375, 500)));
        xImage.Dispose();

        return document;
    }

    private PdfDocument AddGayathri(PdfDocument document, string wwwPath, int times, string codes, string nextName)
    {
        PdfPage pdfPage = document.AddPage();
        pdfPage.Size = PageSize.A4;
        pdfPage.Orientation = PageOrientation.Landscape;
        string headingTitle = "Gayathri Chanting";

        // Get an XGraphics object for drawing
        XGraphics graph = XGraphics.FromPdfPage(pdfPage);

        // Text format
        XStringFormat format = new XStringFormat();
        format.LineAlignment = XLineAlignment.Near;
        format.Alignment = XStringAlignment.Near;
        var tf = new XTextFormatter(graph);

        //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
        XFont bodyFont = new XFont("Verdana", 23, XFontStyle.Regular);
        XFont footerFont = new XFont("Verdana", 14, XFontStyle.Regular);
        XFont headingFont = new XFont("Verdana", 18, XFontStyle.Bold);

        XSolidBrush rect_style3 = new XSolidBrush(XColors.White);
        string mantra = string.Empty;
        if (codes == "gayathri")
        {
            mantra += "Om Bhur Bhuvah Swah " + "\n";
            mantra += "Tat savitur Varenyam" + "\n";
            mantra += "Bhargo Devasya Dheemahi" + "\n";
            mantra += "Dhiyo Yonah Prachodayat" + "\n"; ;
            mantra += "(" + times.ToString() + " times)" + "\n";
            mantra += "Om Shanthi Shanthi Shanthihi";
        }
        else if (codes == "saigayathri")
        {
            mantra += "Om Saieshwaraya Vidmahe " + "\n";
            mantra += "Sathya Devaya Dheemahi" + "\n";
            mantra += "Thanna Sarvah Prachodayath" + "\n";
            mantra += "(" + times.ToString() + " times)" + "\n";
            headingTitle = "Sai Gayathri Chanting";
            mantra += "Om Shanthi Shanthi Shanthihi";
        }

        graph.DrawRectangle(rect_style3, 410, 100, 500, 400);
        tf.DrawString(mantra, bodyFont, XBrushes.Black,
                      new XRect(410, 150, 500, 400), TAlignmentLeft, XUnit.FromCentimeter(1));

        graph.DrawRectangle(rect_style3, 50, 525, 500, 100);
        tf.DrawString($"Next: {nextName}", FooterFont, XBrushes.Gray,
                      new XRect(50, 525, 500, 100), TAlignmentLeft, XUnit.FromCentimeter(1));

        graph.DrawRectangle(rect_style3, 50, 20, 800, 40);
        tf.DrawString(headingTitle, HeadingFont, XBrushes.DarkGoldenrod,
                      new XRect(50, 23, 800 - 300, 40), TAlignmentLeft, XUnit.FromCentimeter(1));

        string SwamiPic = wwwPath + @"/sai-beauty2.jpg";
        XImage xImage = XImage.FromFile(SwamiPic);
        double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
        graph.DrawImage(xImage, new XRect(new XPoint(50, 80), new XSize(325, 395)));
        xImage.Dispose();

        return document;
    }

    private PdfDocument AddCommon(PdfDocument document, string codes, string wwwPath, string nextName)
    {
        PdfPage pdfPage = document.AddPage();
        pdfPage.Size = PageSize.A4;
        pdfPage.Orientation = PageOrientation.Landscape;
        int xVar = 0, yVar = 0;

        // Get an XGraphics object for drawing
        XGraphics graph = XGraphics.FromPdfPage(pdfPage);

        // Text format
        XStringFormat format = new XStringFormat();
        format.LineAlignment = XLineAlignment.Near;
        format.Alignment = XStringAlignment.Near;
        var tf = new XTextFormatter(graph);

        //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
        XFont bodyFont = new XFont("Verdana", 18, XFontStyle.Regular);
        XFont headingFont = new XFont("Verdana", 18, XFontStyle.Bold);
        XFont footerFont = new XFont("Verdana", 14, XFontStyle.Regular);

        XSolidBrush rect_style3 = new XSolidBrush(XColors.White);
        string mantra = string.Empty;
        string pic = @"/sai-bliss2.jpg";
        string title = "Concluding Prayer";
        KeyValuePair<int, int> dimension = new KeyValuePair<int, int>(400, 280);
        KeyValuePair<int, int> position = new KeyValuePair<int, int>(520, 40);
        if (codes == "asathoma")
        {
            mantra += "Asathoma Sath Gamaya " + "\n";
            mantra += "Thamaso Maa Jyothir Gamaya " + "\n";
            mantra += "Mruthyor Maa Amrutham Gamaya" + "\n";
            mantra += "Om Shanthi Shanthi Shanthihi" + "\n";
            mantra += "\n";
            mantra += "From The Unreal, Lead Me To The Real" + "\n";
            mantra += "From Darkness, Lead Me To The Light" + "\n";
            mantra += "From Death, Lead Me To Immortality" + "\n";
            mantra += "Aum Peace, Peace, Peace" + "\n";

            pic = @"/swami-child.png";
            dimension = new KeyValuePair<int, int>(300, 270);
            position = new KeyValuePair<int, int>(520, 40);
        }
        else if (codes == "omtatsat")
        {
            mantra += "Om Tat Sat Sri Narayana Tu" + "\n";
            mantra += "Purushothama Guru Tu" + "\n";
            mantra += "Siddha Buddha Tu, Skanda Vinayaka" + "\n";
            mantra += "Savita Pavaka Tu, Savita Pavaka Tu" + "\n";
            mantra += "Brahma Mazda Tu, Yahva Shakthi Tu" + "\n";
            mantra += "Yeshu Pitha Prabhu Tu" + "\n";
            mantra += "Rudra Vishnu Tu, Ramakrishna Tu" + "\n";
            mantra += "Rahim Tao Tu, Rahim Tao Tu" + "\n";
            mantra += "Vasudeva Go Viswa Roopa Tu" + "\n";
            mantra += "Chidananda Hari Tu" + "\n";
            mantra += "Advitiya Tu Akala Nirbhaya" + "\n";
            mantra += "Atma Linga Siva Tu (Sai) (x 3)" + "\n";

            pic = @"/sai-beauty3.jpg";
            dimension = new KeyValuePair<int, int>(275, 431);
            position = new KeyValuePair<int, int>(480, 60);
        }
        else if (codes == "vibhuthi")
        {
            mantra += "Paramam Pavithram Baba Vibhuthim" + "\n";
            mantra += "Paramam Vichithram Leela Vibhuthim" + "\n";
            mantra += "Paramaartha Ishtaartha Moksha Pradhaanam" + "\n";
            mantra += "Baba Vibhuthim Idham Asrayami" + "\n";
            mantra += "Sacred, Holy and Supreme is Baba’s Vibhuthi" + "\n";
            mantra += "Pouring forth in endless stream His play of Vibhuthi" + "\n";
            mantra += "So auspicious is its might it grants Liberation" + "\n";
            mantra += "Baba’s Vibhuthi its power protects me (Sai)" + "\n";
            mantra += "OM OM OM";
            pic = @"/sai-vibhuthi.jpg";
            dimension = new KeyValuePair<int, int>(200, 300);
            position = new KeyValuePair<int, int>(570, 80);
        }
        else if (codes == "silence")
        {
            mantra += "Silence 2 minutes" + "\n";
            dimension = new KeyValuePair<int, int>(496, 332);
            position = new KeyValuePair<int, int>(170, 80);
            bodyFont = new XFont("Verdana", 23, XFontStyle.Regular);
            xVar = 260;
            yVar = 350;
        }
        else if (codes == "thoughtforday")
        {
            string HTML;
            try
            {
                DateTime date1 = DateTime.Now;
                CultureInfo ci = CultureInfo.InvariantCulture;
                string today = date1.ToString("yyyy-MM-dd", ci);
                string url = string.Format("https://api.sssmediacentre.org/web/saiinspire/filterBy?publishDate={0}&fallback=true", today);

                using (var wc = new WebClient())
                {
                    HTML = wc.DownloadString(url);
                    var result = JsonConvert.DeserializeObject<saiapi.Dto.Results>(HTML);
                    var desc = result.result[0].description;
                    HtmlDocument htmlDocument = new HtmlDocument();
                    htmlDocument.LoadHtml(desc);
                    string plainText = htmlDocument.DocumentNode.InnerText;
                    mantra = WebUtility.HtmlDecode(plainText);
                    mantra = mantra.Replace("<!DOCTYPE html>", "").Trim();
                    title = "Thought for the Day";
                    bodyFont = new XFont("Verdana", 15, XFontStyle.Regular);
                }
            }
            catch (Exception)
            {
                mantra = "In everything you do, use all the strength and talent with which you are endowed, speaking and acting truthfully. At first, you might fail in this and you might encounter difficulties and sufferings. But ultimately, you are bound to succeed and achieve victory and Bliss. Each one of you should pay constant attention to your habits and to the traits of your character. Always remember the maxim, Sathyameva Jayate (Truth alone Triumphs). Through your behavior and your way of life, you can realize the Truth and Paramathma (the Eternal Self).";
                title = "Thought for the Day";
                bodyFont = new XFont("Verdana", 15, XFontStyle.Regular);
            }
            pic = @"/sai-speak.jpg";
            dimension = new KeyValuePair<int, int>(70, 50);
            position = new KeyValuePair<int, int>(700, 20);
        }

        graph.DrawRectangle(rect_style3, 70, 20, 800, 40);
        tf.DrawString(title, HeadingFont, XBrushes.DarkGoldenrod,
                      new XRect(70, 23, 800 - 300, 40), TAlignmentLeft, XUnit.FromMillimeter(2));

        double y = 20;
        double lineHeight = 25;
        graph.DrawRectangle(rect_style3, 75 + xVar, 75 + yVar, 700, 400);
        foreach (var line in mantra.Split('\n'))
        {
            tf.DrawString(line, bodyFont, XBrushes.Black, new XRect(75 + xVar, 75 + yVar + y, 700, 400), TAlignmentLeft, XUnit.FromCentimeter(1));
            y += lineHeight; // move down for next line
        }

        graph.DrawRectangle(rect_style3, 70, 525, 500, 100);
        tf.DrawString($"Next: {nextName}", FooterFont, XBrushes.Gray,
                      new XRect(70, 525, 500, 100), TAlignmentLeft, XUnit.FromMillimeter(2));

        string SwamiPic = wwwPath + pic;
        XImage xImage = XImage.FromFile(SwamiPic);
        double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
        graph.DrawImage(xImage, new XRect(new XPoint(position.Key, position.Value), new XSize(dimension.Key, dimension.Value)));
        xImage.Dispose();

        return document;
    }

    private PdfDocument AddAarthi(PdfDocument document, string codes, string wwwPath, List<string> lyrics, string nextName)
    {
        foreach (string mantra in lyrics)
        {
            PdfPage pdfPage = document.AddPage();
            pdfPage.Size = PageSize.A4;
            pdfPage.Orientation = PageOrientation.Landscape;

            // Get an XGraphics object for drawing
            XGraphics graph = XGraphics.FromPdfPage(pdfPage);

            // Text format
            XStringFormat format = new XStringFormat();
            format.LineAlignment = XLineAlignment.Near;
            format.Alignment = XStringAlignment.Near;
            var tf = new XTextFormatter(graph);

            //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
            XFont bodyFont = new XFont("Verdana", 18, XFontStyle.Regular);
            XFont footerFont = new XFont("Verdana", 14, XFontStyle.Regular);
            XFont headingFont = new XFont("Verdana", 18, XFontStyle.Bold);

            XSolidBrush rect_style3 = new XSolidBrush(XColors.White);

            graph.DrawRectangle(rect_style3, 70, 20, 800, 40);
            tf.DrawString("Mangala Aarthi", HeadingFont, XBrushes.DarkGoldenrod,
                          new XRect(70, 23, 800 - 300, 40), TAlignmentLeft, XUnit.FromCentimeter(2));

            double y = 20;
            double lineHeight = 25;
            graph.DrawRectangle(rect_style3, 70, 70, 700, 400);
            foreach (var line in mantra.Split('\n'))
            {
                tf.DrawString(line, bodyFont, XBrushes.Black, new XRect(70, 70 + y, 700, 400), TAlignmentLeft, XUnit.FromCentimeter(1));
                y += lineHeight; // move down for next line
            }

            graph.DrawRectangle(rect_style3, 70, 525, 500, 100);
            tf.DrawString(nextName, FooterFont, XBrushes.Gray,
                          new XRect(70, 525, 500, 100), TAlignmentLeft, XUnit.FromCentimeter(2));

            string SwamiPic = wwwPath + @"/sai-beauty1.jpg";
            XImage xImage = XImage.FromFile(SwamiPic);
            double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
            graph.DrawImage(xImage, new XRect(new XPoint(490, 40), new XSize(320, 440)));
            xImage.Dispose();

        }

        return document;
    }

    private PdfDocument AddMultiFaith(PdfDocument document, string wwwPath, List<MultiFaithFormat> lyrics, string nextName)
    {
        for (int i = 0; i < lyrics.Count; i++)
        {
            MultiFaithFormat lyric = lyrics[i];
            string nextMulti = ((i + 1) == lyrics.Count) ? nextName : "Next Multi Faith Prayer : " + lyrics[i + 1].Title;
            PdfPage pdfPage = document.AddPage();
            pdfPage.Size = PageSize.A4;
            pdfPage.Orientation = PageOrientation.Landscape;

            // Get an XGraphics object for drawing
            XGraphics graph = XGraphics.FromPdfPage(pdfPage);

            // Text format
            XStringFormat format = new XStringFormat();
            format.LineAlignment = XLineAlignment.Near;
            format.Alignment = XStringAlignment.Near;
            var tf = new XTextFormatter(graph);

            //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
            XFont bodyFont = new XFont("Verdana", 18, XFontStyle.Regular);
            XFont footerFont = new XFont("Verdana", 14, XFontStyle.Regular);
            XFont headingFont = new XFont("Verdana", 18, XFontStyle.Bold);

            XSolidBrush rect_style3 = new XSolidBrush(XColors.White);

            graph.DrawRectangle(rect_style3, 70, 20, 800, 40);
            tf.DrawString(lyric.Title, HeadingFont, XBrushes.DarkGoldenrod,
                          new XRect(70, 23, 800 - 300, 40), TAlignmentLeft, XUnit.FromCentimeter(1));

            // graph.DrawRectangle(rect_style3, 70, 70, 700, 400);
            // tf.DrawString(lyric.Prayer + lyric.Meaning, bodyFont, XBrushes.Black,
            //               new XRect(70, 70, 700, 400), TAignmentLeft, XUnit.FromCentimeter(1));

            double y = 20;
            double lineHeight = 25;
            graph.DrawRectangle(rect_style3, 70, 70, 700, 400);
            foreach (var line in (lyric.Prayer + "\n" + lyric.Meaning).Split('\n'))
            {
                tf.DrawString(line, bodyFont, XBrushes.Black, new XRect(70, 70 + y, 700, 400), TAlignmentLeft, XUnit.FromCentimeter(1));
                y += lineHeight; // move down for next line
            }

            graph.DrawRectangle(rect_style3, 70, 525, 500, 100);
            tf.DrawString(nextMulti, FooterFont, XBrushes.Gray,
                          new XRect(70, 525, 500, 100), TAlignmentLeft, XUnit.FromCentimeter(1));

            string logoPath = wwwPath + @"/sai-logo.jpg";
            XImage xImage = XImage.FromFile(logoPath);
            double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
            graph.DrawImage(xImage, new XRect(new XPoint(700, 20), new XSize(75, 75)));
            xImage.Dispose();

        }

        return document;
    }
    private PdfDocument AddClosing(PdfDocument document, string wwwPath)
    {
        PdfPage pdfPage = document.AddPage();
        pdfPage.Size = PageSize.A4;
        pdfPage.Orientation = PageOrientation.Landscape;

        // Get an XGraphics object for drawing
        XGraphics graph = XGraphics.FromPdfPage(pdfPage);

        // Text format
        XStringFormat format = new XStringFormat();
        format.LineAlignment = XLineAlignment.Near;
        format.Alignment = XStringAlignment.Near;
        var tf = new XTextFormatter(graph);

        //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
        XFont heading1Font = new XFont("Verdana", 18, XFontStyle.Italic);

        XSolidBrush rect_style3 = new XSolidBrush(XColors.White);

        graph.DrawRectangle(rect_style3, 120, 400, 700, 100);
        tf.DrawString("The Voice of God Can Be Heard Only in the Depth of Silence", heading1Font, XBrushes.DarkSlateGray,
                      new XRect(150, 400, 700, 100), TAlignmentLeft, XUnit.FromCentimeter(2));


        string SwamiPic = wwwPath + @"/swami-blessing.jpg";
        XImage xImage = XImage.FromFile(SwamiPic);
        double wRatio = (double)xImage.PixelWidth / (double)xImage.PixelHeight;
        graph.DrawImage(xImage, new XRect(new XPoint(150, 40), new XSize(550, 350)));

        string logo = wwwPath + @"/gc-logo.jpg";
        XImage xImage1 = XImage.FromFile(logo);
        graph.DrawImage(xImage1, new XRect(new XPoint(360, 440), new XSize(120, 120)));


        xImage.Dispose();

        return document;
    }


    private List<string> AarthiLyricsSanskrit()
    {
        string mantra = string.Empty, mantra1 = string.Empty, mantra2 = string.Empty;
        mantra += "Om Jaya Jagadheesa Harey" + "\n";
        mantra += "Swami Sathya Sai Harey" + "\n";
        mantra += "Bhaktha Jana Samrakshaka" + "\n";
        mantra += "Bhaktha Jana Samrakshaka" + "\n";
        mantra += "Parthi Maheshwara" + "\n";
        mantra += "Om Jaya Jagadheesa Harey" + "\n";
        mantra += "\n";

        mantra += "Sashi Vadhana Sree Karaa " + "\n";
        mantra += "Sarva Praana Pathey " + "\n";
        mantra += "Swami Sarva Praana Pathey" + "\n";
        mantra += "Aasritha Kalpa Latheeka" + "\n";
        mantra += "Aasritha Kalpa Latheeka" + "\n";
        mantra += "Aapadh Baandhavaa" + "\n";
        mantra += "Om Jaya Jagadheesa Harey" + "\n";

        mantra1 += "Maatha Pitha Guru Dhaivamu" + "\n";
        mantra1 += "Mari Anthayu Neevey" + "\n";
        mantra1 += "Swami Mari Anthayu Neevey" + "\n";
        mantra1 += "Naadha Brahma Jagan Naatha" + "\n";
        mantra1 += "Naadha Brahma Jagan Naatha" + "\n";
        mantra1 += "Naagendra Shayanaa" + "\n";
        mantra1 += "Om Jaya Jagadheesa Harey" + "\n";
        mantra1 += "\n";

        mantra1 += "Omkaara Roopa Ojaswi" + "\n";
        mantra1 += "Om Saayi Mahadeva" + "\n";
        mantra1 += "Sathya Saayi Mahadeva" + "\n";
        mantra1 += "Mangala Aarathi Anduko" + "\n";
        mantra1 += "Mangala Aarathi Anduko" + "\n";
        mantra1 += "Mandhara Giridhari" + "\n";
        mantra1 += "Om Jaya Jagadheesa Harey" + "\n";

        mantra2 += "Narayana Narayana Om (3 times)" + "\n";
        mantra2 += "Sathya Narayana Narayana Narayana Om" + "\n";
        mantra2 += "Narayana Narayana Om" + "\n";
        mantra2 += "Sathya Narayana Narayana Om" + "\n";
        mantra2 += "Sathya Narayana Narayana Om" + "\n";
        mantra2 += "Om Jai Sad Guru Devaa" + "\n";
        mantra2 += "\n";
        mantra2 += "Om Shanthi Shanthi Shanthihi" + "\n";
        mantra2 += "\n";
        mantra2 += "Samastha Lokha Sukhino Bhavanthu" + "\n";
        mantra2 += "(3 times)" + "\n";
        mantra2 += "\n";
        mantra2 += "Om Shanthi Shanthi Shanthihi" + "\n";
        List<string> aarthi = new List<string>
            {
                mantra,
                mantra1,
                mantra2
            };
        return aarthi;
    }

    private List<string> AarthiLyricsEnglish()
    {
        string mantra = string.Empty, mantra1 = string.Empty, mantra2 = string.Empty;
        mantra += "All praise to You, Lord of the Worlds" + "\n";
        mantra += "Swami Sathya Sai, our Lord" + "\n";
        mantra += "You protect devotees who cling to You" + "\n";
        mantra += "Show Your mercy to us who sing to You" + "\n";
        mantra += "Knowing You are God in human form" + "\n";
        mantra += "All praise to You, Lord of the Worlds" + "\n";
        mantra += "\n";

        mantra += "With captivating grace and loveliness " + "\n";
        mantra += "You do everything to bring us happiness" + "\n";
        mantra += "You're aware of all through infinite consciousness" + "\n";
        mantra += "You are master of every living thing" + "\n";
        mantra += "For devotees You're wish-fulfilling" + "\n";
        mantra += "Helping us when we are in distress" + "\n";
        mantra += "All praise to You, Lord of the Worlds" + "\n";

        mantra1 += "Mother, Father, Teacher and Lord" + "\n";
        mantra1 += "You remind us there is only one, not two" + "\n";
        mantra1 += "Swami, there is truly no one else but You" + "\n";
        mantra1 += "Master of creation, You are adored" + "\n";
        mantra1 += "People of all nations are striving toward" + "\n";
        mantra1 += "Realization of our true reward" + "\n";
        mantra1 += "All praise to You, Lord of the Worlds" + "\n";
        mantra1 += "\n";

        mantra1 += "You are the Word of God, pure and bright" + "\n";
        mantra1 += "The embodiment of all true and right" + "\n";
        mantra1 += "Sathya Sai, fill our hearts with pure delight" + "\n";
        mantra1 += "Do accept our prayer and heed us" + "\n";
        mantra1 += "From darkness we can't bear please lead us" + "\n";
        mantra1 += "With Your might You make our burdens light" + "\n";
        mantra1 += "All praise to You, Lord of the Worlds" + "\n";

        mantra2 += "Narayana Narayana Om (3 times)" + "\n";
        mantra2 += "Sathya Narayana Narayana Narayana Om" + "\n";
        mantra2 += "Narayana Narayana Om" + "\n";
        mantra2 += "Sathya Narayana Narayana Om" + "\n";
        mantra2 += "Sathya Narayana Narayana Om" + "\n";
        mantra2 += "All praise to our Teacher Divine" + "\n";
        mantra2 += "\n";
        mantra2 += "Om Shanthi Shanthi Shanthihi" + "\n";
        mantra2 += "\n";
        mantra2 += "Samastha Lokha Sukhino Bhavanthu (3 times)" + "\n";
        mantra2 += "\n";
        mantra2 += "Om Shanthi Shanthi Shanthihi" + "\n";
        List<string> aarthi = new List<string>
            {
                mantra,
                mantra1,
                mantra2
            };
        return aarthi;
    }

    private List<MultiFaithFormat> MultiFaith()
    {
        string hindu = string.Empty, zoro = string.Empty, budd = string.Empty, christ = string.Empty, judaism = string.Empty, islam = string.Empty, saigayathri = string.Empty;

        hindu += "Om Bhur Buvah Suvaha" + "\n";
        hindu += "Thath Savithur Varenyam" + "\n";
        hindu += "Bhargo Devasya Dheemahi" + "\n";
        hindu += "Dhiyo Yonaha Prachodayath" + "\n";
        hindu += "\n";

        MultiFaithFormat hinduMutliFaith = new MultiFaithFormat
        {
            Title = "HINDUISM",
            Prayer = hindu,
            Meaning = @"We contemplate the glory of Light illuminating the three worlds: gross, subtle, and causal. I am that vivifying power, love, radiant illumination, and divine grace of universal intelligence.We pray for the divine light to illumine our minds."
        };

        zoro += "Ashem Vohu Vahisthem Asti" + "\n";
        zoro += "Ushtha Asti Ushtha Ahmai" + "\n";
        zoro += "Hyat Ashaai Vahistaai Ashem" + "\n";

        MultiFaithFormat zoroMutliFaith = new MultiFaithFormat
        {
            Title = "ZOROASTRIANISM",
            Prayer = zoro,
            Meaning = @"Righteousness is the highest virtue; that alone is happiness."
        };

        budd += "Namo Tassa Bhagavato Arahato Samma Sambuddhassa" + "\n";
        budd += "Buddham Saranam Gachchami Dhammam Saranam Gachchami" + "\n";
        budd += "Sangham Saranam Gachchami" + "\n";

        MultiFaithFormat buddMutliFaith = new MultiFaithFormat
        {
            Title = "BUDDISM",
            Prayer = budd,
            Meaning = @"Salutations to the Blessed One, the holy One, and the Fully Enlightened One. I take refuge in the Buddha, I take refuge in the teaching (righteousness), I take refuge in the community of followers."
        };

        christ += "Our Father, who art in heaven, hallowed be Thy name" + "\n";
        christ += "Thy kingdom come, Thy will be done on earth as it is in heaven" + "\n";
        christ += "Give us this day our daily bread, and forgive us our trespasses" + "\n";
        christ += "As we forgive those who trespass against us" + "\n";
        christ += "And lead us not into temptation, but deliver us from evil" + "\n";
        christ += "For Thine is the kingdom, and the power, and the glory,forever and ever" + "\n";
        christ += "Amen!";

        MultiFaithFormat christMutliFaith = new MultiFaithFormat
        {
            Title = "CHRISTIANITY",
            Prayer = christ,
            Meaning = @""
        };

        MultiFaithFormat judatMutliFaith = new MultiFaithFormat
        {
            Title = "JUDAISM",
            Prayer = "Shma Yisra-el Adonai Elohaynu" + "\n" + "Adonai Echad (x3)",
            Meaning = @"Hear Oh Israel, The Lord is our God. The Lord is One."
        };

        MultiFaithFormat islamMutliFaith = new MultiFaithFormat
        {
            Title = "ISLAM",
            Prayer = "Bismillah Ar-Rahman Ar-Rahim (3x)" + "\n" + "La ilaha illallah, Allah Allah (4x)",
            Meaning = @"There is no God, but God."
        };

        MultiFaithFormat saiMutliFaith = new MultiFaithFormat
        {
            Title = "SAI GAYATHRI",
            Prayer = "Saayeeshvaraaya Vidhmahe" + "\n" + "Sathya-Devaaya Dheemahi" + "\n" + "Thannah-Sarvah Prachodayaath",
            Meaning = @"We know this Sai as Supreme Divinity incarnate. We meditate on this God of Truth. May this Almighty All-in-all Personality lead us on the path of total liberation."
        };

        List<MultiFaithFormat> multiFaiths = new List<MultiFaithFormat>
            {
                hinduMutliFaith,
                zoroMutliFaith,
                buddMutliFaith,
                christMutliFaith,
                judatMutliFaith,
                islamMutliFaith,
                saiMutliFaith
            };

        return multiFaiths;
    }

    internal MemoryStream ExportGraf_Click()
    {
        PdfDocument document = new PdfDocument();
        document.Info.Title = "Table Example";

        GlobalFontSettings.FontResolver = new FontResolver();

        for (int p = 0; p < 1; p++)
        {
            // Page Options
            PdfPage pdfPage = document.AddPage();
            pdfPage.Height = 842;//842
            pdfPage.Width = 590;

            // Get an XGraphics object for drawing
            XGraphics graph = XGraphics.FromPdfPage(pdfPage);

            // Text format
            XStringFormat format = new XStringFormat();
            format.LineAlignment = XLineAlignment.Near;
            format.Alignment = XStringAlignment.Near;
            var tf = new XTextFormatter(graph);

            //XFont fontParagraph = new XFont("Verdana", 8, XFontStyle.Regular);
            XFont fontParagraph = new XFont("Calibri", 16, XFontStyle.Bold);

            // Row elements
            int el1_width = 80;
            int el2_width = 380;

            // page structure options
            double lineHeight = 20;
            int marginLeft = 20;
            int marginTop = 20;

            int el_height = 30;
            int rect_height = 17;

            int interLine_X_1 = 2;
            int interLine_X_2 = 2 * interLine_X_1;

            int offSetX_1 = el1_width;
            int offSetX_2 = el1_width + el2_width;

            XSolidBrush rect_style1 = new XSolidBrush(XColors.LightGray);
            XSolidBrush rect_style2 = new XSolidBrush(XColors.DarkGreen);
            XSolidBrush rect_style3 = new XSolidBrush(XColors.Red);

            for (int i = 0; i < 30; i++)
            {
                double dist_Y = lineHeight * (i + 1);
                double dist_Y2 = dist_Y - 2;

                // header della G
                if (i == 0)
                {
                    graph.DrawRectangle(rect_style2, marginLeft, marginTop, pdfPage.Width - 2 * marginLeft, rect_height);

                    tf.DrawString("column1", fontParagraph, XBrushes.White,
                                  new XRect(marginLeft, marginTop, el1_width, el_height), XUnit.FromCentimeter(2));

                    tf.DrawString("column2", fontParagraph, XBrushes.White,
                                  new XRect(marginLeft + offSetX_1 + interLine_X_1, marginTop, el2_width, el_height), XUnit.FromCentimeter(2));

                    tf.DrawString("column3", fontParagraph, XBrushes.White,
                                  new XRect(marginLeft + offSetX_2 + 2 * interLine_X_2, marginTop, el1_width, el_height), XUnit.FromCentimeter(2));

                    // stampo il primo elemento insieme all'header
                    graph.DrawRectangle(rect_style1, marginLeft, dist_Y2 + marginTop, el1_width, rect_height);
                    tf.DrawString("text1", fontParagraph, XBrushes.Black,
                                  new XRect(marginLeft, dist_Y + marginTop, el1_width, el_height), XUnit.FromCentimeter(2));

                    //ELEMENT 2 - BIG 380
                    graph.DrawRectangle(rect_style1, marginLeft + offSetX_1 + interLine_X_1, dist_Y2 + marginTop, el2_width, rect_height);
                    tf.DrawString(
                        "text2",
                        fontParagraph,
                        XBrushes.Black,
                        new XRect(marginLeft + offSetX_1 + interLine_X_1, dist_Y + marginTop, el2_width, el_height),
                        XUnit.FromCentimeter(2));


                    //ELEMENT 3 - SMALL 80

                    graph.DrawRectangle(rect_style1, marginLeft + offSetX_2 + interLine_X_2, dist_Y2 + marginTop, el1_width, rect_height);
                    tf.DrawString(
                        "text3",
                        fontParagraph,
                        XBrushes.Black,
                        new XRect(marginLeft + offSetX_2 + 2 * interLine_X_2, dist_Y + marginTop, el1_width, el_height),
                        XUnit.FromCentimeter(2));


                }
                else
                {

                    //if (i % 2 == 1)
                    //{
                    //  graph.DrawRectangle(TextBackgroundBrush, marginLeft, lineY - 2 + marginTop, pdfPage.Width - marginLeft - marginRight, lineHeight - 2);
                    //}

                    //ELEMENT 1 - SMALL 80
                    graph.DrawRectangle(rect_style1, marginLeft, marginTop + dist_Y2, el1_width, rect_height);
                    tf.DrawString(

                        "text1",
                        fontParagraph,
                        XBrushes.Black,
                        new XRect(marginLeft, marginTop + dist_Y, el1_width, el_height),
                        XUnit.FromCentimeter(2));

                    //ELEMENT 2 - BIG 380
                    graph.DrawRectangle(rect_style1, marginLeft + offSetX_1 + interLine_X_1, dist_Y2 + marginTop, el2_width, rect_height);
                    tf.DrawString(
                        "text2",
                        fontParagraph,
                        XBrushes.Black,
                        new XRect(marginLeft + offSetX_1 + interLine_X_1, marginTop + dist_Y, el2_width, el_height),
                        XUnit.FromCentimeter(2));


                    //ELEMENT 3 - SMALL 80

                    graph.DrawRectangle(rect_style1, marginLeft + offSetX_2 + interLine_X_2, dist_Y2 + marginTop, el1_width, rect_height);
                    tf.DrawString(
                        "text3",
                        fontParagraph,
                        XBrushes.Black,
                        new XRect(marginLeft + offSetX_2 + 2 * interLine_X_2, marginTop + dist_Y, el1_width, el_height),
                        XUnit.FromCentimeter(2));

                }

            }


        }


        MemoryStream ms = new MemoryStream();
        document.Save(ms, false);
        byte[] buffer = new byte[ms.Length];
        ms.Seek(0, SeekOrigin.Begin);
        ms.Flush();
        ms.Read(buffer, 0, (int)ms.Length);
        ms.Position = 0;
        return ms;
    }
}

internal class MultiFaithFormat
{
    public string Title { get; set; }
    public string Prayer { get; set; }
    public string Meaning { get; set; }
}
