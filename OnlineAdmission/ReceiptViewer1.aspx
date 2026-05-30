<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ReceiptViewer1.aspx.cs" Inherits="OnlineAdmission_ReceiptViewer1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<title></title>
    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script type="text/javascript">
        function ClickHereToPrint() {
            var tempFrame = $('#ifrmPrint')[0];
            var tempFrameWindow = tempFrame.contentWindow ? tempFrame.contentWindow : tempFrame.contentDocument.defaultView;
            tempFrameWindow.focus();
            tempFrameWindow.print();
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
    <center>
        <a href="#" onclick="ClickHereToPrint();"><font color="blue">Print</font></a></center>
    <iframe id="ifrmPrint" runat="server" src="" height="500px;" width="500px;" frameborder="0">
    </iframe>
    </form>
</body>
</html>
