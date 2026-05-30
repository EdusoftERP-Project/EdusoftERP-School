<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SearchEngine.aspx.cs" Inherits="SearchEngine"
     %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script language="javascript" type="text/javascript">
        $(document).ready(function () {                   
            var $jq = jQuery.noConflict();           
            $("#dateofjoining").mask("99/99/9999", { placeholder: "dd/mm/yyyy" });
            $("#dateofjoining").blur(function() {
                return validateDate($("#dateofjoining")[0].value, $("#dateofjoining"));
            });

           
            $('#txtname').bind('keyup', function(e) {
                if (LTrim($('#txtname')[0].value) != "") {
                    if ($('#txtname')[0].value.length >= 1) {
                        fngetName();
                    }
                }
            });                     
        });      
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {

                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function(r) {
                        $(FieldName).focus();
                    });
                }
            }
        }           
        debugger;
        function fnrequiredvalue() {
        deleteRow('autocompleteTable');
        $('#dvheader').hide();
           $.ajax({
                type: "POST",
                url: "SearchEngine.aspx/getName",
                data: "{Search:'" + $('#txtname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#dvheader').show();
                        addTableRow('#autocompleteTable', msg);

                        $('#autocompleteTable').show();
                        $('#btndownload').prop('disabled', null);
                        $('#btndownload').focus()
                        document.body.style.cursor = "default";
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#txtgprnumber').focus();
                            $('#dvheader').hide();
                            $('#btndownload').attr('disabled', 'disabled');
                            document.body.style.cursor = "default";
                        });
                    }
                }
            });
           $('#btnsearch').prop('disabled', 'disabled');          
        }
        //Create table for existing index data
        debugger;
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);           
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:8%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:8%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:8%;'align='center' >";                               
                                 //            tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox("+msg.d[z].ReceiptNo +");'>View</a></font>";
                                 // tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ViewAcadmicyeardetails1(" + msg.d[z].L + ");'>Go</a></font>";
                                 tds += "<font style='font-family: Verdana; color: Blue;'><a href="+ msg.d[z].L +">Go</a></font>";
                                 tds += "</td>";
                                 break;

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

        function ClearForm() {                                 
            $('#txtname')[0].value = "";          
            deleteRow('autocompleteTable');            
            $('#btnsearch').attr('disabled',null);
            $('#btndownload').attr('disabled', 'disabled');
            $('#dvheader').hide();
           
        }
        debugger;
        function Redirectpage(studcode) {

            //  window.open('StudentDetails.aspx?ReceiptNo=1', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

           // window.open(studcode);
            //window.open(studcode);
            debugger;
            window.redirect(studcode);
        }       
  //moti start
        function GetMenuFeeDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "SearchEngine.aspx/GetMenusAccess",
                data: '{}',
                success: function (msg) {
                    if (msg.d.length > 0) {

                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                        }
                        for (var k = 6; k < 17; k++) {
                            var b = true;
                            for (var p = 0; p < arr.length; p++) {
                                if (k == arr[p]) {
                                    b = false;
                                    var id = "#g" + k;
                                    $(id).show();
                                }
                            }
                            if (b) {
                                var id = "#g" + k;
                                $(id).hide();
                            }
                        }
                    }
                    else {
                        for (var k = 6; k < 17; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });           
        }
        //moti end

    </script>

    <input type="hidden" id="hiddenschool" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Search >> Welcome to Search Details</span>
    <div class="header" style="padding-left:38%;background-color:#20b2aa">
    </div>
    <div class="form">
        <table class="table table-bordered" style="width:90%; margin:0px auto;" id='table' >
            <tr>
                <td style="height: 10px;" colspan="4">
                </td>
            </tr>            
            <td style="width: 40.1%;" class="Label" align="right">
                    Find&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtname" autocomplete="off" placeholder="find menu/sub-menu" class="inputText  form-control input-sm" type="text" onblur="DoBlur(this);"  onfocus="DoFocus(this);" style="margin-left: 12px;width: 169px;"/>
                </td>                               
                    
            <tr>
                <td style="width: 10%;" align="center" colspan="4">
                    <input class="btn btn-primary" id="btnsearch" value="Search" type="button" onclick="fnrequiredvalue();" />
                   <input type="reset" value="Clear" class="btn btn-primary" id="btnclear" onclick="location.reload();">                   
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />                   
                </td>
            </tr>
        </table>
        <br />
        <div style="display: none; background-color: Silver; font-weight: bold; font-size: larger;"
            id="dvheader" align="left">&emsp;
            Search Details
        </div>
        <table id="autocompleteTable" class="table table-striped table-bordered" style="width: 100%; display: none;">
            <tr align="center" style=" color:Blue;">
                <td style="width: 8%; font-weight: bold;">
                    Sr No
                </td>
               <td style="width:8%; font-weight: bold;">
                  Name
                </td>                
                <td style="width: 8%; font-weight: bold;">
                    View Page
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
