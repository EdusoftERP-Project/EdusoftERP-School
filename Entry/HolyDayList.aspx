<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HolyDayList.aspx.cs" Inherits="Entry_HolyDayList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <style type="text/css">
      a
      {
      	color:#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
</style>
     <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 	
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>  
<script type="text/javascript" language="javascript">

    $(document).ready(function () {
        debugger;
        $('#wait').hide();
        //moti
        $("#autocompleteTable").show();
        $('#txthide').hide();
        $("#table1").hide();
        $('#Submit1')[0].value = "Update";
        //  $("#ddlUID").hide();
        //    $('#ddldivision').val("0");
        //  $('#txtdate')[0].value = fngetDate();
        existhlydetail("0");
        deleteRow('autocompleteTable');
        $('#txthide').hide();
        //end
        $('#txthide').hide();
       $('#txtid').prop('disabled','disabled');
        $('#autocompleteTable').hide();
        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();
    });


//    $("#txtdate").click(function () {
//        return validateDate($("#txtdate")[0].value, "#txtdate");
//    });
//    $("#txtdate").blur(function () {
//        if ($("#txtdate")[0].value != "")
//            return validateDate($("#txtdate")[0].value, "#txtdate");
//        else
//            $("#txtdate").focus();
//    });

    function holydetail() {
       
        
        var checked;

        debugger;
        if ($('#chkactive')[0].checked == false) {
            
            checked = 1;
        }
        else {

            checked = 1;
        }
        if (!$.trim($("#txtdate").val())) {
            jAlert('Please enter the message', 'Information Message', function (r) {
                $('#txtdate').focus();
            });
            return;
        }
        if (!$.trim($("#txttodayday").val())) {
            jAlert('Please enter the Day', 'Information Message', function (r) {
                $('#txttodayday').focus();
            });
            return;
        }
        if (!$.trim($("#txtsubject").val())) {
            jAlert('Please enter the Holiday Title', 'Information Message', function (r) {
                $('#txtsubject').focus();
            });
            return;
        }
        //if ($('#Checkbox3').is(":checked")) {
        //    //  alert("Hello! I am an alert box!!");
        //    $('#tdRTE').show();
        //} else {
        //    $('#tdRTE').hide();
        //}
        //if ($('#Checkbox3').is(":checked"))
        if (!$('input[name=rdx]:checked').val()) {
            jAlert('Please Check Holiday For', 'Information Message', function (r) {
            });
            return;
        }
        
        $('#wait').show();
        debugger;
        var ListDetails = [                        //0
     $('#txtdate')[0].value,                    //0             //1  
     $('#txttodayday')[0].value,                     //1        //2
      $('#txtsubject')[0].value,                   //2          //3
       $('input[name=rd]:checked').val(),       //  3
       checked,                                    //4
            $('#txtid')[0].value,            
            $('input[name=rdx]:checked').val()//5              //4
       ];



        var jsonText = JSON.stringify({ ilist: ListDetails });
//         $.ajax({
//         type:"POST",
//         data:jsonText,
//         url: "HolyDayList.aspx/holydetail1",
//         contentType: "application/json; charset=utf-8",
//            dataType: "json",
//            success: function (msg) {
         $.ajax({
             type: "POST",
             data: jsonText,
             url: "HolyDayList.aspx/holydetail1",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 $('#wait').hide();
              //  if (msg.d != -100) {
                    //  if (msg.d == 3) {
                    if(msg.d.toString()!="0"){
                        if (msg.d == 143) {
                        $('#Submit1').prop('disabled', 'disabled');
                        jAlert(' Record Send Successfully', 'Information Message', function (r) {
                            window.location.reload();
                            $('#txtdate').focus();
                            $('#wait').hide();
                        });
                    }
                    else if (msg.d == 0) {
                        $('#wait').hide();
                        $('#Submit1').prop('disabled', 'disabled');
                        jAlert(' Record Already Exists', 'Information Message', function (r) {
                            window.location.reload();
                        });
                    }
                    else if (msg.d == 766) {
                      $('#wait').hide();
                      jAlert(' Record Updated Successfully', 'Information Message', function (r) {
                          window.location.reload();
                    });
                    $('#wait').hide();
                }
                }
                     
              },
            error: function () {
            }
        });
    }

    function existhlydetail() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + 0 + "'}",
            url: "HolyDayList.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {
                
                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').show();
                    addTableRowDetails('#autocompleteTable', msg);
                }
                else {
                    jAlert('Record not found', 'Information Message');
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
}
function ConfirmDelete(control) {
    jConfirm("Are you sure you want to delete?", "Warning", function (r) {
        if (r) {
            fnDelete(control);
        }
    });
}

function fnDelete(control) {
    debugger;

    $.ajax({
        type: "POST",
        data: "{ID:" + control + "}",
        url: "HolyDayList.aspx/DeleteMssg",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg.d == "100") {
                jAlert("Record deleted Successfully", "Message", function () {
                    window.location.reload(); existhlydetail("0");
                });
            }
            else {
                jAlert("Sorry", "Please try again", function () {
                    window.location.reload(); existhlydetail("0");
                });
            }
        },
        error: function (msg) {
            jAlert("Error Occured", "Message", function () {
                window.location.reload();
            });
        }
    });
}
   function existhlydetail1(id) {
       debugger;
   $.ajax({
       type: "POST",
       data: "{ID:'" + id + "'}",
       url: "HolyDayList.aspx/existholydetail",
       contentType: "application/json; charset=utf-8",
       datatype: "json",
       success: function (msg) {
           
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
                        tds += "<td style='width:5%;' align='center'>";
                        tds += count;
                        tds += "</td>";
                        break;
//                   case 1:
//                      tds += "<td style='width:20%;' align='center' >";
//                      tds += msg.d[z].Class;
//                      tds += "</td>";
//                      break;
                    case 1:
                        tds += "<td style='width:5%;' align='center' >";
                        tds += msg.d[z].BatchFor;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:5%;' align='center' >";
                        tds += msg.d[z].ClassFor;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:5%;' align='center' >";
                        tds += msg.d[z].ClassGroup;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:5%;' align='center' >";
                        if (msg.d[z].cheque == "1") {
                            tds +="Student";
                        }
                        else if (msg.d[z].cheque == "2") {
                            tds += "Staff";
                        }
                        else {
                            tds += "ALL";
                        }
                        tds += "</td>";
                        break;
//                    case 4:
//                        tds += "<td style='width:5%;' align='center' >";
//                        tds += msg.d[z].Name;
//                        tds += "</td>";
//                        break;
                  case 5:
                     debugger;
                        tds += "<td style='width:5%;' align='center'>";
                             //                      var Access = '<%= Session["Access"] %>';
                               //                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                        tds += "<a href='#'  onclick='existhlydetail1(" + msg.d[z].Class + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                        tds += "</td>";
                        tds += "<td style='width:5%;' align='center'>";
                        //                      var Access = '<%= Session["Access"] %>';
                        //                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                      tds += "<a href='#'  onclick='ConfirmDelete(" + msg.d[z].Class + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></span></a>"
                        tds += "</td>";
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

function AssignvalueTextBoxes(item) {
    debugger;
    $('#table1').show();
    $("#txtid")[0].value = item.Class;
    $('#txtdate')[0].value = item.BatchFor;
    $('#txttodayday')[0].value = item.ClassFor;
    $("#txtsubject")[0].value = item.ClassGroup;
   // $("#txtactive")[0].value = item.Name;
    if (item.Name == "True") {
        //$('#chkactive')[0].checked == true;
        $('#chkactive').attr("checked", "checked")
    }
    else {
      //  $('#chkactive')[0].checked == false;
        $('#chkactive').attr("checked", "checked")


    }  
    if (item.cheque == "1"){
        $('#Studentradiockb').attr('checked', 'checked');
    }
    else if (item.cheque == "2") {
        $('#Staffradiockb').attr('checked', 'checked');
    }
    else {
        $('#Allradiockb').attr('checked', 'checked');
    }
  //  $("#chkactive")[0].value = item.HActive;
}

function rdoclick(ratio) {
    debugger;
    if (ratio.value == "1") {
        //     $('#ddldivision').val("0");
        $("#table1").show();
        //  $("#ddlUID").val("0");
         // $("#txtid").val("0");
        $('#ddldate').val("0");
        //$('#txttodayday').val("0");
       // $("#txtsubject").val("0");
        $("#chkactive").val("0");
      //  $('#txtdate')[0].value = fngetDate();
       
        $("#autocompleteTable").hide();
        $('#Submit1')[0].value = "Submit";
        //                $('#txtstudentcode')[0].value = "";
        deleteRow('autocompleteTable');
        $('#txthide').hide();
        cleartext();
        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();
    }
    else {
        debugger;
        $("#autocompleteTable").show();
        $('#txthide').hide();
        $("#table1").hide();
        $('#Submit1')[0].value = "Update";
        //  $("#ddlUID").hide();
        //    $('#ddldivision').val("0");
      //  $('#txtdate')[0].value = fngetDate();
       existhlydetail("0");
        deleteRow('autocompleteTable');
        $('#txthide').hide();
    }
}
function cleartext() {
    debugger;
$('#txtdate')[0].value = "",
$('#txttodayday')[0].value = "",
$('#txtsubject')[0].value = ""

}

</script> 


  <span style="color:maroon; font-family:Book Antiqua;font-size:medium;" id="SpanTitle"> 
Mobile App >> Holiday </span>
    <input id="Hidden1" type="hidden" enableviewstate="true" />
<div class="header" style="padding-left:0px;color:White; font-family:Book Antiqua">
    <center><input id="Radio1" class="radioButton"  name="rd" value="1"  type="radio" onclick="rdoclick(this);"/>&nbsp;CREATE
       <input id="Radio2" class="radioButton" name="rd" value="2"  checked="checked" style="display:none;" type="radio" onclick="rdoclick(this);"/><%--UPDATE--%>
       </center>
</div>
<div>
<table class="table table-bordered"  align="center" border="0" id="table1" style=" font-family:Book Antiqua;width:70%;">
<tr id="txthide">
<td>
id
</td>
<td style="width:92px">
<input id="txtid"class="inputText"type="text" />
</td>
</tr>
<tr>
<td align="right" <%--style="width: 45%"--%>>
Date&nbsp;<span style="color:red">*</span>
</td>
<td style="width: 217px">
<input id="txtdate" class="inputText" type="text" />
</td>
    <td style="width: 2%" align="right">
     Day&nbsp;<span style="color:red">*</span>
</td>
<td style="width: 377px">   
<input id="txttodayday"  type="text" />
</td>
</tr>
 <tr>
 <td align="right" <%--style="width: 45%" --%>>
Holiday Title&nbsp;<span style="color:red">*</span>
 </td>
 <td style="width: 377px" colspan="4">
 <textarea id="txtsubject"  cols="50" style="height: 100px; width: 425px;" rows="2"></textarea>
 </td>
<%-- <td style="width: 92px;display:none;">
 Active
 </td>--%>
 
 <td style="display:none;">
 <input id="chkactive" type="checkbox" />
 </td>    
 </tr> 
    <tr> <td colspan="12"> <center>
        <input  class="radioButton" id="Allradiockb" name="rdx" value="0"  type="radio" checked="checked" />&nbsp;ALL
       &nbsp;&nbsp;
        <input  class="radioButton" id="Studentradiockb" name="rdx" value="1"  type="radio" />&nbsp;Holiday for Student
       &nbsp;&nbsp;<input  class="radioButton" name="rdx" id="Staffradiockb" value="2" type="radio" />&nbsp;Holiday for Staff
       </center></td></tr>
 <tr>
 <td colspan="5" align="center">
 <%--  <input class="btn btn-success" id="Submit1" type="button" onclick=" holydetail();" value="Submit" style="WIDTH: 66px;" />
  
     <input class="btn btn-danger" id="Submit2" type="submit" value="Clear" onclick="winodw.location='HolyDayList.aspx'" />
     <input class="btn btn-info" id="Submit3" type="button" value="Exit"onclick="window.location='../Home/HomeDashboard'" />--%>
      <input class="button" id="Submit1" value="Submit" type="button" onclick="holydetail();" />           
       <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();"  />
      <input class="button" id="btnexit" value="Exit" type="button" onclick="location.href = '../Home/HomPg.aspx'"/>
 </td>
 </tr>  
</table>
</div>
<table  align="center" class="table table-condensed table-bordered data-table" style="width: 80%; font-family:Book Antiqua" id="autocompleteTable">
<tr>
<td style="width:5%; font-weight:bold; color:Blue;" align="center">
Sr.No.
</td>
<%--<td style="width:5%;" align="center">
ID
</td>--%>
<td style="width:20%; font-weight:bold; color:Blue;" align="center">
Date
</td>
<td style="width:5%; font-weight:bold; color:Blue;" align="center">
Day
</td>
<td style="width:5%; font-weight:bold; color:Blue;" align="center">
Holiday List
</td>
<td style="width:5%; font-weight:bold; color:Blue;" align="center">
Holiday For
</td>
<td style="width:5%;font-weight:bold; color:Blue;" align="center">
Update
</td>
<td style="width:5%; font-weight:bold; color:Blue;" align="center">
Delete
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

