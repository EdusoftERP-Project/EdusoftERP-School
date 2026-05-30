<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentExamRemarkReport.aspx.cs" Inherits="Reports_StudentExamRemarkReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



   <script type="text/javascript" language="javascript">
       $(document).ready(function () {
           $('#wait').hide();
           $('#TRstudentcode').hide();

           fngetbatchcode("3");


           $('#ddlclass').bind('change', function () {
               debugger;
               if ($('#ddlclass option:selected').val() == "TENTH" || $('#ddlclass option:selected').val() == "X") {
                   debugger;
                   //                        $("option[value='2']").remove();
                   //                        $("option[value='4']").remove();

                   $("#ddlsemester option[value='2']").remove();
                   $("#ddlsemester option[value='4']").remove();

                   $("#ddlsemester").append('<option value="4">FIRST PRELIMINARY</option>');
                   $("#ddlsemester").append('<option value="2">SECOND PRELIMINARY</option>');


               }
               else {
                   $("#ddlsemester option[value='2']").remove();
                   $("#ddlsemester option[value='4']").remove();

                   $("#ddlsemester").append('<option value="4">SECOND UNIT TEST</option>');
                   $("#ddlsemester").append('<option value="2">SECOND TERM</option>');
               }


           });


           $('#ddlbatch').bind('change', function () {
               $('#ddlclass').val("0");

               if ($(this).val() != "0") {
                   fngetStandard($('#ddlbatch option:selected').text());
               }
           });


           $('#ddlclass').bind("change", function () {
               if ($(this).val() != "0") {
                   fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
               }
           });


       });

       function Fninsert() {
           debugger;
           $('#wait').show();
           document.getElementById("btnsubmit").disabled = true;

           $.ajax({
               type: "post",
               url: "StudentExamRemarkReport.aspx/datainformation",
               data: "{batch:'" + $('#ddlbatch option:selected').text() + "',standard:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtapplicant')[0].value + "', update:'" + $('input[name=inputRadion]:checked').val() + "',Semester:'" + $('#ddlsemester option:selected').val() + "'}",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg != "null" && msg != null) {
                       if (msg.d != "null" && msg.d != null) {
                           if (msg.d.length > 0) {
                               addTableRow('#autocompleteTable', msg);

                               $('#btnview').attr('disabled', null);
                               $('#wait').hide();
                           }
                       } $('#wait').hide();
                   } $('#wait').hide();
               },
               error: function () {
                   $('#wait').hide();
                   jAlert('Information', 'Data Not Found', function () {

                   });
               }
           });
       }




       function fnImagesave(image, Id, st) {
           debugger;
           var fileUpload = $("#" + image.id).get(0);

           var files = fileUpload.files;
           var imags = files[0].name;
           var data = new FormData();
           for (var i = 0; i < files.length; i++) {
               data.append(files[i].name, files[i]);
           }

           $.ajax({

               url: "FileHandler.ashx",
               type: "POST",
               data: data,
               contentType: false,
               processData: false,
               success: function (file, response) {

                   if (response != "Error") {

                       $('#HiddenPhoto')[0].value = "../AdmissionForm/" + imags;
                       fnInsertImage(Id, st);
                   }
               },
               error: function (err) {
                   alert(err.statusText)
               }
           });
       }




       function fnInsertImage(Id, st) {


           if ($('#HiddenPhoto')[0].value == "") {
               jAlert('Please select Image', 'Information Message', function (r) {
                   $('#txtbatchno').focus();
               });
               return;
           }
           var ListDetails =
             [
             Id,
             $('#HiddenPhoto')[0].value,
             st
             ];
           $('#btnsubmit').prop('disabled', 'disabled');
           var jsonText = JSON.stringify({ ilist: ListDetails });

           $.ajax
            ({
                type: "POST",
                data: jsonText,
                url: "StudentExamRemarkReport.aspx/InsertupdateDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "Error" && msg.d != "") {
                        switch (msg.d) {
                            case "100":
                                jAlert('Document Inserted successfully.', 'Information Message', function (r) {
                                    $('#image_')
                                });
                                break;
                            case "50":
                                jAlert('Error occured while inserting Image.', 'Information Message', function (r) {
                                });
                                break;
                        }
                    }
                    else {
                        jAlert('Error occured', 'Information Message', function (r) {
                        });
                        return;
                    }

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Information Message', function (r) {
                    });
                    return;
                }
            });
       }

       //Add table Row
       function addTableRow(jQtable, msg) {
           debugger;
           var table = document.getElementById(jQtable.replace('#', ''));
           jQtable = $(jQtable);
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
                               tds += "<td style='width:5%;'align='center'>";
                               tds += count;
                               tds += "</td>";
                               break;
                           case 1:
                               tds += "<td style='width:10%;'align='left'>";
                               tds += msg.d[z].StudentCode;
                               tds += "</td>";
                               break;
                           case 2:
                               tds += "<td style='width:10%;'align='left' >";
                               tds += msg.d[z].ClassFor; //   standard
                               tds += "</td>";
                               break;
                           case 3:
                               tds += "<td style='width:10%;'align='left' >";
                               tds += msg.d[z].Division; // Div

                               tds += "</td>";
                               break;
                           case 4:
                               tds += "<td style='width:20%;'align='left' >";
                               tds += msg.d[z].Name; 

                               tds += "</td>";
                               break;
                          
                           case 5:
                               tds += "<td style='width:15%;'align='left'>";
                               tds += msg.d[z].BookName;
                               tds += "</td>";
                               break;
                           case 6:
                               tds += "<td style='width:15%;'align='left'>";
                               tds += msg.d[z].CompanyExpense_Name;
                               tds += "</td>";
                               break;
                           case 7:
                               tds += "<td style='width:18%;'align='left'>";
                               tds += msg.d[z].CompanyAddress;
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




       function insertupdateremark(code) {
           debugger;

           var table = document.getElementById('autocompleteTable');

           var count = table.rows.length

           if (count == 1) {
               jAlert('Please enter Categories', 'Information Message', function (r) {
               });
               return;
           }
           var result = "";
           var rows = $('#autocompleteTable tr:gt(0)');

           //if update then delete the record
           //            if ($('input[name=Chknewupdate]:checked').val() == "2")
           //                FunctionDelete();

           rows.each(function (index) {
               debugger;
               var pro = "", intrest = "", improvement = "";
               $(this).children("td").each(function () {
                   debugger;
                   if (this.childNodes.length > 0) {
                       debugger;
                       //select-one For DropDown && text for textbox
                       if (this.childNodes[0].type == "select-one") {
                           debugger;
                           //alert(this.childNodes[0].value);
                           if (this.childNodes[0].name == "category1") {
                               pro = this.childNodes[0].value;
                               if (pro == "0") {
                                   jAlert('Please Select pro', 'Warning Message', function (r) {
                                       this.childNodes[0].focus();
                                   });
                                   return;
                               }
                           }
                           else if (this.childNodes[0].name == "category2") {
                               intrest = this.childNodes[0].value;
                               if (intrest == "0") {
                                   jAlert('Please Select intrest', 'Warning Message', function (r) {
                                       this.childNodes[0].focus();
                                   });
                                   return;
                               }
                           }
                           else if (this.childNodes[0].name == "category3") {
                               improvement = this.childNodes[0].value;
                               if (improvement == "0") {
                                   jAlert('Please Select improvement', 'Warning Message', function (r) {
                                       this.childNodes[0].focus();
                                   });
                                   return;
                               }
                           }

                           debugger;
                           if (pro != "" && intrest != "" && improvement != "" && pro != "Select" && intrest != "Select" && improvement != "Select") {
                               debugger;

                               $.ajax({
                                   type: "POST",
                                   data: "{code:'" + code + "',pro:'" + pro + "',intrest:'" + intrest + "',improvement:'" + improvement + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',standard:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',Semester:'" + $('#ddlsemester option:selected').val() + "'}",
                                   url: "StudentExamRemarkReport.aspx/insertremark",
                                   contentType: "application/json;charset=utf-8",
                                   dataType: "json",
                                   success: function (msg) {
                                       debugger;
                                       //                                       if (msg.d != "[]") {
                                       //                                           $.each(JSON.parse(msg.d), function (index, obj) {
                                       //                                               $("#ddlProgress_" + NO + "").append("<option value='" + obj.remark + "'>" + obj.remark + "</option>");
                                       //                                           });
                                       //                                       }
                                       jAlert("Record Inserted", "Information Message", function (r) {

                                       });
                                       code = "";
                                       intrest = "";
                                       improvement = "";
                                   },
                                   error: function (msg) {
                                       jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                                       });
                                   }
                               });
                           }
                       }
                   }
               });
           });
       }

       function populateddlProgress(NO) {
           debugger;

           $.ajax({
               type: "POST",
               data: "{Category:0}",
               url: "StudentExamRemarkReport.aspx/GetGroupNames",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg.d != "[]") {
                       $.each(JSON.parse(msg.d), function (index, obj) {
                           $("#ddlProgress_" + NO + "").append("<option value='" + obj.remark + "'>" + obj.remark + "</option>");
                       });
                   }

               },
               error: function (msg) {
                   jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                   });
               }
           });
       }


       function populateddlInterest(NO) {
           debugger;

           $.ajax({
               type: "POST",
               data: "{Category:0}",
               url: "StudentExamRemarkReport.aspx/GetGroupNames1",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg.d != "[]") {
                       $.each(JSON.parse(msg.d), function (index, obj) {
                           $("#ddlInterest_" + NO + "").append("<option value='" + obj.remark + "'>" + obj.remark + "</option>");
                       });
                   }

               },
               error: function (msg) {
                   jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                   });
               }
           });
       }

       function populateddlImprovement(NO) {
           debugger;

           $.ajax({
               type: "POST",
               data: "{Category:0}",
               url: "StudentExamRemarkReport.aspx/GetGroupNames2",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg.d != "[]") {
                       $.each(JSON.parse(msg.d), function (index, obj) {
                           $("#ddlImprovement_" + NO + "").append("<option value='" + obj.remark + "'>" + obj.remark + "</option>");
                       });
                   }

               },
               error: function (msg) {
                   jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                   });
               }
           });
       }

       function OnRadioClick(ratio) {
           $('#ddlbatch').val("0");
           $('#ddlclass').val("0");
           $('#ddldivision').val("0");
           if (ratio.value == "2") {
               $('#ddlbatch').val("0");
               $('#ddlclass').val("0");
               $('#ddldivision').val("0");
               deleteRow('autocompleteTable');
           }
           if (ratio.value == "1") {
               $('#ddlbatch').val("0");
               $('#ddlclass').val("0");
               $('#ddldivision').val("0");
               deleteRow('autocompleteTable');
           }
       }



       function GetGroups(control) {
           debugger;
           var id = control.id.split('_');
           var category = control.value;
           var count = id[1];
           //alert(category);

           $.ajax({
               type: "POST",
               data: "{Category:'" + category + "'}",
               url: "StudentExamRemarkReport.aspx/GetGroupNames",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if ($("input[name='Chknewupdate']:checked").val() == 1) //Append Value Should not be Empty on Updation
                   {
                       $("#ddlProgress_" + count + "").empty();
                   }
                   //    $("#ddlProgress_" + count + "").append("<option value='0'>--Select--</option>");

                   if (msg.d != "[]") {
                       $.each(JSON.parse(msg.d), function (index, obj) {



                           $("#ddlProgress_" + count + "").append("<option value='" + obj.remark + "'>" + obj.remark + "</option>");

                       });
                   }
                   else {

                   }
               },
               error: function (msg) {
                   jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                   });
               }
           });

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


</script>
 <input type="hidden" id="HiddenPhoto" enableviewstate="true" />
<%--<span style="color:Maroon; font-family: Book Antiqua; font-size:medium;" >Documents >> Upload Admission Documents</span>--%>
 <%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       EXAMINATION >> STUDENTS REMARKS REPORT</span>--%>

<%--<div class="header" style="background-color:#D6E5F5; color:#050D14;">

<input id="rbtnew" value="1" name="inputRadion" type="radio" onclick="OnRadioClick(this);" checked="checked" class="inputRadio" />&nbsp;&nbsp;ADDITION
<input id="rbtexisting" value="2" name="inputRadion" type="radio" onclick="OnRadioClick(this);"  class="inputRadio" />&nbsp;&nbsp;UPDATION
</div>--%>

<div class="form">
 <table class="data-table " width="100%" id="table1">

 <tr>
   <td class="Label" align="right" style="width: 35%;">
        Section &nbsp;&nbsp;
     </td>
        <td style="width: 15%;">
         <select id="ddlbatch" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
       
   <td class="Label" align="right" style="width: 15%;">
        Standard &nbsp;&nbsp;
     </td>
        <td style="width: 35%;">
         <select id="ddlclass" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
          </tr>


        <tr>
   <td class="Label" align="right" style="width: 35%;">
        Division &nbsp;&nbsp;
     </td>
        <td  style="width: 15%;">
         <select id="ddldivision" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
          


                <td class="Label" align="right" style="width: 15%;">
                    Semester&nbsp;&nbsp;
                </td>
                <td  style="width: 35%;">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;">
                       <option value="3">First Unit Test</option>
                        <option value="1">First Term</option>
                        <option value="4">Second Unit Test</option>
                        <option value="2">Second Term</option>
                    </select>
                </td>
                </tr>
                         <tr id='TRstudentcode'>
    <td class="Label" align="right" style="width: 35%;">
        Student Code &nbsp;&nbsp;
     </td>
        <td  style="width: 15%;">
           <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
              class="form-control input-sm" style="width: 150px" />
          </td>
          </tr>
<tr>
<td colspan="6" align="center">
<input id="btnsubmit" type="button" value="Submit" onclick="Fninsert();" />
<input id="btnclear" type="button" value="Clear"onclick="location.reload();" />
<input id="btnexit" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
</td>
</tr>
</table>

 <div id="name">
   <table id="autocompleteTable" align="center" style="width: 100%;" class="data-table">
<tr>
<td  style="width: 5%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Sr No.</b>
</td>
<td style="width: 10%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB;" align="left">
<b>Student Code</b>
</td>
<td  style="width: 10%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Standard</b>
</td>
<td  style="width: 10%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Division</b>
</td>
<td style="width: 20%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB;" align="left">
<b>Student Name</b>
</td>
<td  style="width: 15%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Special Progress</b>
</td >
<td  style="width: 15%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Interest/Hobbies</b>
</td>
<td  style="width: 15%;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Improvement </b>
</td>
<%--<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b> </b>
</td>--%>

</tr>
</table>

  </div>  
</div>
   <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>



</asp:Content>

