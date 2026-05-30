<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BranchWiseBookDetails.aspx.cs" Inherits="Library_BranchWiseBookDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
  <%--  <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>

    <%--===========================================================JAvascript===================================================================--%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            debugger;
            $("#txtaccess").bind("keyup", function (e) {
                debugger;
                fnAccessionAutoComplete();
            });

            fngetbookcategory();
            fngetbooktype();
            fngetBookTItle();
            fngetAuthor();
            //fninsert();

        });

        //Autocomplete AccessionNO

        function fnAccessionAutoComplete() {
            $.ajax({
                type: "POST",
                url: "BranchWiseBookDetails.aspx/AccessAutoComple",
                data: "{AccessionNo:'" + $("#txtaccess")[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtaccess").autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#txtaccess')[0].value = LTrim(RTrim(loc_array[0]));


                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Error MEssage', function () {
                    });
                }
            });
        }

        //Book Status
        function fngetbookcategory() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BranchWiseBookDetails.aspx/Getbookcategory",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtbookcat').get(0).options.length = 0
                        $('#txtbookcat').get(0).options[0] = new Option("Select", "0");
                        $('#txtbookcat').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#txtbookcat').get(0).options[$('#txtbookcat').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create book category master', 'Information Message', function (r) {
                            $('#txtbookcat').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }

        //RackNo
        function fngetbooktype() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BranchWiseBookDetails.aspx/Getbooktype",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtbooktype').get(0).options.length = 0
                        $('#txtbooktype').get(0).options[0] = new Option("Select", "0");
                        $('#txtbooktype').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#txtbooktype').get(0).options[$('#txtbooktype').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create Book Type master', 'Information Message', function (r) {
                            $('#txtbooktype').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }

        //Book Title
        function fngetBookTItle() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BranchWiseBookDetails.aspx/GetBookDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtbooktitle').get(0).options.length = 0
                        $('#txtbooktitle').get(0).options[0] = new Option("Select", "0");
                        $('#txtbooktitle').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#txtbooktitle').get(0).options[$('#txtbooktitle').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create Book Title', 'Information Message', function (r) {
                            $('#txtbooktitle').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }

        //AuthorNAme
        function fngetAuthor() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BranchWiseBookDetails.aspx/GetAuthorDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtauthor').get(0).options.length = 0
                        $('#txtauthor').get(0).options[0] = new Option("Select", "0");
                        $('#txtauthor').get(0).options[0] = new Option("YYY", "YYY");
                        $.each(msg.d, function (index, item) {
                            $('#txtauthor').get(0).options[$('#txtauthor').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create Author Namer', 'Information Message', function (r) {
                            $('#txtauthor').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }

        //On Submit Btn
        function fninsert() {
            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "BranchWiseBookDetails.aspx/InsetMethod",
                //                data: "{AccessionNo:'" + $("#txtaccess")[0].value + "',BookSatatus:'" + $("#txtbookstatus")[0].value + "',RackNo:'" + $("#txtrackno")[0].value + "',BookTitle:'" + $("#txtbooktitle")[0].value + "',AuthorName:'" + $("#txtauthor")[0].value + "'}",
                data: "{AccessionNo:'" + $("#txtaccess")[0].value + "',BookCategory: '" + $('#txtbookcat option:selected').text() + "',BookType:'" + $('#txtbooktype option:selected').val() + "',BookTitle:'" + $('#txtbooktitle option:selected').text() + "',AuthorName:'" + $('#txtauthor option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#btnsubmit").attr('disabled', true);
                    $("#btnview").attr('disabled', false);
                    if (msg.d.length > 0) {
                        $('#wait').hide();
                        deleteRow('autocompleteTable1');
                        addTableRow('#autocompleteTable1', msg);
                    }
                    else {
                        jAlert('Record not found.', 'Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Message', function (r) {
                        $('#wait').hide();
                    });
                }
            });
        }

        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i <= n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Access;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Rate;
                                tds += "</td>";
                                break;
                            //                            case 5: 
                            //                                tds += "<td style='width:20%;'align='left' >"; 
                            //                                tds += msg.d[z].Rate; 
                            //                                tds += "</td>"; 
                            //                                break; 
                            case 7:
                                //                                tds += "<td style='width:5%;'align='center' >";
                                //                                if ($('#rbtexisting').is(':checked')) {
                                //                                    tds += "<a href='#' onclick=UpdateRecord('" + msg.d[z].BatchCode + "') class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                //                                }
                                //                                else if ($('#rbtdelelation').attr("selected", true)) {
                                //                                    tds += "<a href='#' onclick=PromptAlert('" + msg.d[z].BatchCode + "') class='btn btn-info btn-xs'><b>delete</b>&emsp;<span class='glyphicon glyphicon-delete'></span></a>"
                                //                                }
                                //                                tds += "</td>";
                                //                                break;
                        }
                    }
                    tds += '</tr>';

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
        }



        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }

        function ShowmodaldialogueBox() {
            window.open('../reports/ReportViewer.aspx?FileName=BranchWiseBookDetails.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        }
    </script>
     <%--===========================================================HTML=====================================================================--%>
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Library >>Book Details BranchWise Report</span>--%>
    <div>
       <table style="width: 90%;font-family: Book Antiqua;" class="table table-bordered" id="table1" align="center" border="0" >
              <tr>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 5px;">
                Accession NO
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="txtaccess" value="YYY" />
            </td>
             <td align="left" colspan="2" style="color:Red;">
                ENTER &nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL
                   </td>    
            </tr>
           <tr>
                 <td class="Label"style="width: 20%;" align="Right" style="padding-left:20px;">
                   Book Category:&nbsp;&nbsp;
                </td>
                <td align="left">
                        <select id='txtbookcat'class ="form-control input-sm">
                        <option>Select</option>
                        </select>
                </td> 
                    <td></td>
                </tr>
                 <tr>
                 <td class="Label" style="width: 20%;" align="Right" style="padding-left:20px;">
                    Book Type:&nbsp;&nbsp;
                </td>
                <td align="left">
                        <select id='txtbooktype' class="form-control input-sm">
                        <option>Select</option>
                        </select>
                </td> 
                    <td></td>
                </tr>
                 <tr>
                 <td class="Label" style="width: 20%;" align="Right" style="padding-left:20px;">
                    Book Title:&nbsp;&nbsp;
                </td>
                <td align="left">
                        <select id='txtbooktitle' class="form-control input-sm">
                        <option>Select</option>
                        </select>
                </td> 
                    <td></td>
                </tr>
                 <tr>
                 <td class="Label" style="width: 20%;" align="Right" style="padding-left:20px;">
                   Author Name:&nbsp;&nbsp;
                </td>
                <td align="left">
                        <select id='txtauthor' class="form-control input-sm">
                        <option>Select</option>
                        </select>
                </td> 
                <td></td>
                </tr>
                <tr>
            <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="btn btn-primary" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload()='../Library/LiabraryManagement.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>

            </table>

             <table id="autocompleteTable1" class="data-table" style="width: 90%; text-align:center;font-family: Book Antiqua;">
            <tr style="color:Blue;" >
                <td style="width: 5%; display :none;">
                    <input id="Checkbox1" type="checkbox" />
                </td>
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
                <td style="width: 4%; font-weight: bold; font-size: small;">
                   AccessionNo
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    BookTitle 
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
               Author                </td>
                 <td style="width: 6%; font-weight: bold; font-size: small;">
                 BookCategory
     </td>            
                <td style="width: 4%; font-weight: bold; font-size: small;">
       BookType
           
                </td>
                
            </tr>
        </table>
            </div>
              <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>

</asp:Content>

