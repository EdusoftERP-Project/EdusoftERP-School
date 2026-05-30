<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReportViewer.aspx.cs" Inherits="Reports_ReportViewer"
     %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>SCHOOL MANAGEMENT SYSTEM</title>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <link rel="stylesheet" type="text/css" href="../App_Themes/StyleSheet.css" />

    <script type="text/javascript">
function ClickHereToPrint(){
    var tempFrame = $('#docPreview')[0];          
    var tempFrameWindow = tempFrame.contentWindow? tempFrame.contentWindow : tempFrame.contentDocument.defaultView;          
         tempFrameWindow.focus();          
         tempFrameWindow.print();
}
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <center>
        <a href="#" onclick="ClickHereToPrint();"><font color="blue">Print</font></a></center>
    <center>
        <iframe id="docPreview" src="" style="width: 100%; height: 620px;" frameborder="0"
            runat="server"></iframe>
    </center>
    </form>
</body>
</html>
