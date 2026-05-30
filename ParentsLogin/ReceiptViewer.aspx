<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReceiptViewer.aspx.cs" Inherits="Retrieval_ReceiptViewer" EnableSessionState="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SCHOOL MANAGEMENT SYSTEM</title>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    

  <span style="color:maroon; font-family:Book Antiqua;font-size:medium;" id="SpanTitle"></span>

    <script type="text/javascript">
function ClickHereToPrint()
{
    var tempFrame = $('#ifrmPrint')[0];          
    var tempFrameWindow = tempFrame.contentWindow? tempFrame.contentWindow : tempFrame.contentDocument.defaultView;          
         tempFrameWindow.focus();          
         tempFrameWindow.print();
}
    </script>

</head>
<body  style="max-width:576px;">
    <form id="form1" runat="server">
    <center>
       <div> <a href="#" onclick="ClickHereToPrint();" style="background-color:Blue; text-decoration:none; color:White; width:150px; height:80px; font-size:large; font-family:Times New Roman;"><font >Print</font></a></div>
    <iframe id="ifrmPrint" runat="server" src="" height="500px;" width="500px;" frameborder="0">
    </iframe>
    </center>
    </form>
</body>
</html>
