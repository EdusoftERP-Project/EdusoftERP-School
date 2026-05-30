<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="UID.aspx.cs" Inherits="Master_UID" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            debugger;
            $('#autocompleteTable').hide();
            if ($('input[name=radioname]:checked').val()=="1") {
                fngetbatchcode("1");
            }
            $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $('#ddlbatch').bind('change', function () {
                debugger;
                fngetStandard($('#ddlbatch option:selected').text());
            });

            $('#ddlU-DiseNO').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlU-DiseNO option:selected')[0].text);
                }
            });
            $('#ddlbatch').focus();
            //new
            $("#autocompleteTable").show();
            $("#table1").hide();
            //  $("#ddlUID").hide();
            //    $('#ddldivision').val("0");
            $('#Button1')[0].value = "Update";
            fnGetExistingDetails("0");
            deleteRow('autocompleteTable');
            //end
        });

        if ($('#ddlbatch option:selected').text() == "Select") 
        {
            jAlert('Please Select Section', 'Information Message', function (r) {
                $('#txtcontact').focus();
            });
           // return;
        }

        

            function getdetails() {
                debugger;
                if ($('#ddlbatch option:selected').text() == "Select" || $('#ddlbatch option:selected').text() == "SELECT" || $('#ddlbatch option:selected').text() == "") {
                    jAlert('Please Select Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                     return;
                }
                if ($('#txtdise')[0].value == "") {
                    jAlert('Please Enter U-Dise No.', 'Information Message', function (r) {
                        $('#txtdise').focus();
                    });
                    return;
                }

                if ($('#ddlbatch option:selected').text() != "Select" && $('#txtdise')[0].value != "") {
                var ListDetails = [
     $('#ddlbatch option:selected').text(), //0
     $('#txtdise')[0].value, //1
     $('input[name=radioname]:checked').val()//2
    ];

                var jsonText = JSON.stringify({ ilist: ListDetails });

                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "UID.aspx/getstudent",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != -100) {
                            if (msg.d == 3) {
                                jAlert(' Record Inserted Successfully', 'Information Message', function () {
                                    window.location.reload();
                                });
                            }
                            else {
                                jAlert(' Record Already Exists', 'Information Message', function () {
                                });
                            }
                        }
                        else {
                            jAlert(' Record Updated Successfully', 'Information Message', function () {
                                window.location.reload();
                            });
                        }



                    },
                    error: function () {
                    }
                });
            }
        }

    function fnGetExistingDetails() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{id:'"+ 0 +"'}",
            url: "UID.aspx/GetExistingBatchDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {

                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').show();
                    addTableRowDetails('#autocompleteTable', msg);
                    $('#autocompleteTable').show();
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }

    function GetExistingDetails1(ID) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{id:'" + ID + "'}",
            url: "UID.aspx/GetExistingBatchDetails",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').hide();
                    AssignvalueTextBoxes(msg.d[0]);
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }
    function AssignvalueTextBoxes(item) {
        debugger;

        $('#table1').show();
        // $('#UID')[0].value = item.BatchID;
        $('#ddlbatch').children('option').remove();
        $("#ddlbatch").append("<option>" + (item.BatchCode) + "</option>");
        //$('#ddlbatch')[0].text= item.BatchCode;
        $('#txtdise')[0].value = item.Handicap_Des; 
        
    }

    function addTableRowDetails(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        //            var Access = '<%= Session["Access"] %>';
        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='left'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:20%;' align='left' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='left' >";
                            tds += msg.d[z].Handicap_Des;
                            tds += "</td>";
                            break;
                        case 3:
                            debugger;
                            tds += "<td style='width:5%;' align='center'>";
                            //var Access = '<%= Session["Access"] %>';
                           // if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#'  onclick='GetExistingDetails1(" + msg.d[z].BatchID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            var User = '<%=Session["UserName"]%>';
                            if (User.toLowerCase().trim() == "admin" || User.toLowerCase().trim() == "superadmin") {
                                debugger;
                                tds += "<td style='width:5%;' align='center'>";
                                tds += "<a href='#' id=moti onclick='PromptAlert(" + msg.d[z].BatchID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
                                tds += "</td>";
                            }
                            else {
                                $('#moti').hide();                                
                            }    
                            break;

                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            });
        }
        $('#autocompleteTable input:text').each(function (index) {
            var textbox = $(this)[0];
        });
    }




    function deleteRow(tableID) {
        debugger;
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
   

    function rdoclick(ratio) {
        debugger;
        if (ratio.value == "1") {
            //     $('#ddldivision').val("0");
            $("#table1").show();
            //  $("#ddlUID").val("0");
            $('#ddlbatch').val("0");
            $('#ddlU-DiseNO').val("0");
         
            $("#autocompleteTable").hide();
           
            //                $('#txtstudentcode')[0].value = "";
            deleteRow('autocompleteTable');
            //window.location.reload();
            if ($('input[name=radioname]:checked').val() == "1") {
                fngetbatchcode("1");
            }
            $('#Button1')[0].value = "Submit";
        }
        else {
            $("#autocompleteTable").show();
            $("#table1").hide();
            //  $("#ddlUID").hide();
        //    $('#ddldivision').val("0");
            $('#Button1')[0].value = "Update";
            fnGetExistingDetails("0");
            deleteRow('autocompleteTable');
           
        }
    }

    function PromptAlert(ID) {
        jConfirm('Are you sure, you want to delete this School U-Dise details', 'Alert', function (r) {
            if (r) {
                fndeleteuidmoti(ID);
            }
        });
    }
    debugger;
    function fndeleteuidmoti(ID) {
        $.ajax(
               {
                   type: "POST",
                   url: "UID.aspx/Deleteuidmoti",
                   data: "{ID:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "":
                               jAlert('School U-Dise Deleted Successfully', 'Record Deleted', function (r) {
                                   location.reload("UID.aspx");
                               });
                               break;
                           case "50":
                               jAlert('School U-Dise not deleted, Section have students.', 'Record not Deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('School U-Dise not deleted.', 'Record not Deleted', function (r) {
                                   location.reload("UID.aspx");
                               });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
    } 


    </script>
<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
Masters >> School U-Dise Details
</span>--%>
<div class="header" style="color:FloralWhite; padding-left:0px;">
<center>
<input id="Radio1" type="radio" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;&nbsp;
<input id="Radio2" type="radio" checked="checked" name="radioname" value="2" onclick="rdoclick(this);" style="display:none;"/><%--&nbsp;&nbsp;UPDATE--%>
<%--&nbsp;&nbsp;&nbsp;--%>
</center>
</div>

<table class="data-table" style="width: 100%;" id="table1">
<%--<tr>
<td class="Label" align="right" style="width: 40%;">
                    UID &nbsp;&nbsp;
                </td>
                <td>
                  <input id="Text1" type="text" class="form-control input-sm" />
                
                </td>
                
</tr>--%>
<tr>
<td class="Lable1" align="right" style="width: 40%">
Section<span style="color:red">*</span>
</td>
<td style="width: 184px">
                    <select id="ddlbatch" style="width: 180px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>
            
</tr>
<tr>
<td class="Label" align="right" style="width: 40%;">
                    UDISE No <font color="red" style="font-size:larger">*</font>
                   
                </td>
                <td>
                  <input id="txtdise" type="text" class="form-control input-sm" maxlength="15"/>
                
                </td>
                
</tr>
<tr>
    
<td colspan="5" align="center">
  <input id="Button1" type="button" class="btn-primary"value="Submit"onclick="getdetails();" />
 <%-- <input id="Button2" type="button" class="btn-danger"value="Refresh" onclick="location.reload();"/>
  <input id="Button3" type="button" value="Exit"onclick="window.location='../Home/HomeDashboard'" />--%>
    <input class="btn btn-danger" id="btnclear" value="Refresh" type="button"  onclick="location.reload();" />
  <input class="btn btn-primary" id="btnexit" value="Exit" type="button"     onclick="window.location = '../Home/HomPg.aspx'" />
</td>
</tr>
</table>
<table  align="center" class="table table-condensed table-bordered data-table" style="width: 70%;" id="autocompleteTable">
<tr>
<td style="width:5%;color:#2A11CB ;font-weight: 700;" align="left">
Sr. No.
</td>
<td style="width:20%;color:#2A11CB ;font-weight: 700;" align="left">
Section
</td>
<td style="width:5%;color:#2A11CB ;font-weight: 700;" align="left">
U-Dise No.
</td>
<td style="width:5%;color:#2A11CB ;font-weight: 700;" align="center">
Update
</td>
<td style="width:5%;color:#2A11CB ;font-weight: 700;" align="center">
 Delete
 </td>
</tr>



</table>

</asp:Content>

