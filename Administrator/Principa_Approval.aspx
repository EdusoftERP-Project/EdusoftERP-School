<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Principa_Approval.aspx.cs" Inherits="Home_Principa_Approval" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">


        $(document).ready(function () {
            debugger;
            $('#autocompleteTable').show();
            $('#autocompleteTable1').hide();
            $('#txtassignment').hide();
            $('#txtpdf').hide();
            $('#txtvideo').hide();
            $('#inputTbl').hide();
            viewdata1();
        });


        function rdoclick(ratio) {
            debugger;
            if (ratio.value == "1") {
                //window.location.reload();
                $('#autocompleteTable').show();
                $('#autocompleteTable1').hide();
                viewdata1()

            }
            else {
                debugger;
                //window.location.reload();
                $('#autocompleteTable1').show();
                $('#autocompleteTable').hide();
                viewdata2()

            }
        }



        //        function assigndetail() {
        //            $('#autocompleteTable').show();
        //            $('#txtassignment').hide();
        //            $('#txtpdf').hide();
        //            $('#txtvideo').hide();
        //            $('#inputTbl').hide();
        //        }

        function viewdata1() {
            deleteRow('autocompleteTable');
            $('#wait').show();
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "Principa_Approval.aspx/DisplayData1",
                data: "{radio:'" + $('input[name=rd]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        debugger;
                        $('#autocompleteTable').show();
                        $('#Table1').hide();
                        addData('#autocompleteTable', msg);
                        $('#wait').hide();
                    }
                }
            });
        }

        function viewdata2() {
            $('#wait').show();
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "Principa_Approval.aspx/DisplayData1",
                data: "{radio:'" + $('input[name=rd]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        debugger;
                        $('#autocompleteTable1').show();
                        $('#Table1').hide();
                        addData('#autocompleteTable1', msg);
                        $('#wait').hide();
                    }
                }
            });
        }



        function existhlydetail1(Class) {
            debugger;
            $.ajax({
                type: "POST",
                //data: "{batch:'" + $('#hiddenBatchId')[0].value + "',semester:'" + $('#ddlsem1 option:selected').val() + "',Sub:'" + $('#txtSub1 option:selected').text() + "',Date:'" + $("#txtdate1")[0].value + "', radio:'" + $('input[name=rd]:checked').val() + "', batchcodetext: '" + $("#txtbatch1")[0].value + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', topic: '" + $('#Select2 option:selected').text() + "',teacher: '" + $('#txtteacher1 option:selected').text() + "'}",
                data: "{ID:'" + Class + "'}",
                url: "Principa_Approval.aspx/existholydetail1",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        //deleteRow("autocompleteTable");
                        $('#autocompleteTable').hide();
                        $('#autocompleteTable1').hide();
                        //$('#Table1').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                },
                // 
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
                }
            });
        }

        function approval() {
            debugger;

            $.ajax({
                type: "POST",
                url: "Principa_Approval.aspx/InsertNotes",
                data: "{batch:'" + $('#Text1')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record Saved successfully ", "Information Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert("Something Went Wrong", "Information Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }

                    else if (msg.d == "50") {
                        jAlert("Your Approval Done  ", "Information Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please try again", "Error Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
            });
        }


        function approval1() {
            debugger;

            $.ajax({
                type: "POST",
                url: "Principa_Approval.aspx/InsertNotes1",
                data: "{batch:'" + $('#Text1')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record Saved successfully ", "Information Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }
                    else if (msg.d == "-100") {
                        jAlert("Something Went Wrong", "Information Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }

                    else if (msg.d == "50") {
                        jAlert("Record deleted Successfully ", "Information Message", function () {
                            window.location.reload();
                            return false;
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured.Please try again", "Error Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
            });
        }


        function AssignvalueTextBoxes(item) {
            debugger;
            $('#inputTbl').show();
            $("#Text1")[0].value = item.Class;
            $('#txtdate')[0].value = item.BatchFor;
            $('#txttodayday')[0].value = item.Division;

            //$("#ddlbatch")[0].value = item.DriverName;
            $("#ddlbatch").empty();
            $("#ddlbatch").append("<option value='NA'>" + item.DriverName + "</option>").attr("selected", "selected");
            $("#ddlclass").empty();
            $("#ddlclass").append("<option value='NA'>" + item.Access + "</option>").attr("selected", "selected");

           
            $("#ddldivision").empty();
            $("#ddldivision").append("<option value='NA'>" + item.ClassGroup + "</option>").attr("selected", "selected");

            
            $("#txtteacher").empty();
            $("#txtteacher").append("<option value='NA'>" + item.MotherMail + "</option>").attr("selected", "selected");
            // $("#ddlsem")[0].value = item.MotherMail;
//            var a = item.Name;
//            var b = item.Level
//            if (a != "") {
//                $("#txthomework")[0].value = item.Name;
//                //$("#Radio3").prop("checked", true);
//                $("#txtassignment").show();
//            }
//            else if (a == "" && b == "") {

//                var vikas = item.FilledDate;
//                $("#hiddenFileName")[0].value = vikas;
//                // $("#Radio4").prop("checked", true);
//                $("#txtpdf").show();
//            }
//            else {
//                $("#txtnoticearea")[0].value = item.Level;
//                //$("#Radio5").prop("checked", true);
//                $("#txtvideo").show();
//            }
//            if ($("#ddlsem")[0].value = item.MotherMail == "") {
//                $("#sanketsemestervalue").hide();
//                $("#sanketsemester").hide();
//            }

//            else {
//                $("#ddlsem").empty();
//                $("#ddlsem").append("<option value='NA'>" + item.MotherMail + "</option>").attr("selected", "selected");
//            }
            $("#txtSub").empty();
            $("#txtSub").append("<option value='NA'>" + item.FatherMail + "</option>").attr("selected", "selected");
            $("#txttopic").empty();
            $("#txttopic").append("<option value='NA'>" + item.SelfMail + "</option>").attr("selected", "selected");
            $("#txtchapter").empty();
            $("#txtchapter").append("<option value='NA'>" + item.Caste + "</option>").attr("selected", "selected");
            $('#txtchequedate')[0].value = item.Subject;

            //        $("#txtSub")[0].value = item.ClassGroup;
            $("#txtnoticearea").attr("disabled", true);
            $("#txthomework").attr("disabled", true);
            $("#hiddenFileName").attr("disabled", true);
            $("#Radio3").attr("disabled", true);
            $("#Radio4").attr("disabled", true);
            $("#Radio5").attr("disabled", true);
            $("#txtteacher2").attr("disabled", true);
            $("#txtbatch").attr("disabled", true);
            $("#ddlsem").attr("disabled", true);
            $("#txtSub").attr("disabled", true);
            $("#Select1").attr("disabled", true);

            $("#ddlbatch").attr("disabled", true);
            $("#ddlclass").attr("disabled", true);
            $("#ddldivision").attr("disabled", true);
            $("#txtteacher").attr("disabled", true);
            $("#txttopic").attr("disabled", true);
            $("#txtchapter").attr("disabled", true);
            $("#txtchequedate").attr("disabled", true);
        }




        function addData(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            debugger;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                var a = msg.d[z].Division;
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
                                tds += "<td align='center'  style='width:7%;'>";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + count + "</span>";
                                }
                                else {
                                    tds += count;
                                }
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%; display:none;' align='center'>";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + msg.d[z].Class + "</span>";
                                }
                                else {
                                    tds += msg.d[z].Class;
                                }
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td align='center'  style='width:13%;'>";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + msg.d[z].BatchFor + "</span>";
                                }
                                else {
                                    tds += msg.d[z].BatchFor;
                                }
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='center'  style='width:8%;' >";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + msg.d[z].Access + "-" + msg.d[z].ClassGroup + "</span>";
                                }
                                else {
                                    tds += msg.d[z].Access + "-" + msg.d[z].ClassGroup;
                                }
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td align='center'   style='width:13%;'>";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + msg.d[z].Name + "</span>";
                                }
                                else {
                                    tds += msg.d[z].Name;
                                }
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td align='center'  style='width:25%;' >";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + msg.d[z].FatherMail + "</span>";
                                }
                                else {
                                    tds += msg.d[z].FatherMail;
                                }
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td  align='center' style='width:20%;' >";
                                if (a == "2") {
                                    tds += "<span style='color:red'>" + msg.d[z].SelfMail + "</span>";
                                }
                                else {
                                    tds += msg.d[z].SelfMail;
                                }
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td align='center' style='width:19%;' >";
                                // tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                tds += "<a href='#'  onclick='existhlydetail1(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>View</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
            debugger;
            try {
                var table = document.getElementById(tableID);
                var rowcount = table.rows.length;

                for (var i = 1; i < rowcount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowcount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }


        function assigndetail() {
            deleteRow('autocompleteTable');
            $('#autocompleteTable').show();
            $('#txtassignment').hide();
            $('#txtpdf').hide();
            $('#txtvideo').hide();
            $('#inputTbl').hide();
        }

        function btndelete() {
            debugger;

            $.ajax({
                type: "POST",
                data: "{ID:'" + $('#Text1')[0].value + "'}",
                url: "Principa_Approval.aspx/DeleteMssg",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record deleted Successfully", "Message", function () {
                            window.location.reload();
                            //getexistingnews();
                        });
                    }
                    else {
                        jAlert("Error Occured.Please try again", "Message", function () {
                            //getexistingnews();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured", "Message", function () {
                    });
                }
            });
        }



       
 </script>
 <input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
<input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
<input type="hidden" id="hiddenNotesPath" enableviewstate="true" />  
<input type="hidden" id="hiddenFileName" enableviewstate="true" /> 

<br />
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Principal Approval  </span>--%>
        <div class="header" style="color:White;padding-left:0px;">
        <center><input id="Radio1" class="radioButton" checked="checked" name="rd" value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">FOR APPROVAL</span>
        <input id="Radio2" class="radioButton" name="rd" value="2" type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">APPROVED/</span>
        <span style=" font-family:Book Antiqua; color:red">DELETED</span></center>
     </div>
 <table style="width: 70%;color:Black;font-weight:bold;margin-top:25px;" class="data-table" id="inputTbl" align="center"
border="0">
<tr>

<td style="display:none;">ID</td>
<td style="display:none;"><input type="text" class="form-control input-sm" style="width: 250px;" id="Text1" /></td>
<td align="right">
DATE
</td>
<td width="50%">
<input type="text" class="input-sm form-control inputText" style="width: 140px;"
                    id="txtdate" placeholder="DD/MM/YYYY" onblur="GetDayName();"  disabled="disabled"/>
</td>
<td align="right">
    Day
</td>
<td>
<input id="txttodayday" class="inputText" type="text" disabled="disabled" />
</td>
</tr>
<tr>
               <td style="height: 5px;" align="right" colspan="1">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 403px">
                    <select id="ddlbatch" class="form-control input-sm" style="width: 200px;">
                   
                    </select>
                </td>
                
               <td style="height: 5px; width:171px" align="right" colspan="1">
                    Standard&nbsp;&nbsp;
                </td>
                <td colspan=2; class="Label" align="left">
                    <select id="ddlclass" class="form-control input-sm" style="width: 200px;">
                    </select>
                </td>
              
            </tr>
            <tr>
             <td style="height: 5px;" align="right" colspan="1">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" >
                    <select id="ddldivision" class="form-control input-sm" style="width: 200px;">
                    </select>
                </td>
                <td style="height: 5px;" align="right" colspan="1">
                    Class Teacher&nbsp;&nbsp;
                </td>
                <td colspan=2; class="Label" align="left" >
                    <select id="txtteacher" class="form-control input-sm" style="width: 200px;">
                    </select>
                </td>
                </tr>
                <tr>
                <td align="right" class="Label" > Subject Name </td>
<td>
  <select class="form-control input-sm" id="txtSub" style="width: 200px;" >
                    </select>

 </td>
 <td align="right" class="Label" >Topic Name </td>
<td >
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txttopic" style="width: 200px;" >
                    </select>

 </td>
            </tr>
            <tr>
        
            
          <td style="text-align:right";>Chapter/Content Name</td>
<td colspan=2;><input type="text" class="form-control input-sm" style="width: 480px;" id="txtchapter" /></td>
            </tr>
            <tr>

<td colspan=4 style="width: 275px; padding-left:4px" align="left" id="Td1">
                        <span>HomeWork Submission Date&nbsp;&nbsp;<span style="display: inline-block;">
                            <input id="txtchequedate" placeholder="DD/MM/YYY" style="width: 145px;" class="form-control input-sm"  required/>
                        </span></span>
                    </td>
</tr>
<tr>
 <td colspan="5" align="center">
     <input class="btn btn-warning" id="Submit1" type="button" value="Back" onclick="assigndetail();" />
    <input  class="btn btn-primary" id="Submit2" value="Approval" type="button" onclick="approval();" />
    <input class="btn btn-github" id="btnexit" value="Delete" type="button" onclick="approval1();" />
 

 </td>
 </tr>

</table>


 <table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%;" id="autocompleteTable">
<tr>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SR.No.
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
ID
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Date
</td>

<td style="width:5%;color:Blue; font-weight:bold;" align="center">
                    <b>Standard/Div</b>
                </td>
          <td style="width:5%;color:Blue; font-weight:bold;" align="center">
                    <b> Class Teacher</b>
                </td>
                     <td style="width:5%;color:Blue; font-weight:bold;" align="center">
                    <b>Subject Name</b>
                </td>
                <td style="width:5%;color:Blue; font-weight:bold;" align="center">
                    <b>Topic Name</b>
                </td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
View
</td>
</td>

</tr>
</table>

<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%;" id="autocompleteTable1">
<tr>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SR.No.
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
ID
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Date
</td>
<td style="width: 8%;color:Blue;font-weight:bold;" align="center">
                    <b>Standard/Div</b>
                </td>
          <td style="width: 10px; color:Blue; font-weight:bold;" align="center">
                    <b> Class Teacher</b>
                </td>
                     <td style="width: 10px; color:Blue;font-weight:bold;" align="center">
                    <b>Subject Name</b>
                </td>
                <td style="width: 10px; color:Blue;font-weight:bold;" align="center">
                    <b>Topic Name</b>
                </td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
View
</td>

</tr>
</table>
<div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

