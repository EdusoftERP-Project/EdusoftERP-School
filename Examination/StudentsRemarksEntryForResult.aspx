<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentsRemarksEntryForResult.aspx.cs" Inherits="Entry_StudentsRemarksEntryForResult" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


   <script type="text/javascript" language="javascript">
       $(document).ready(function () {
           $('#wait').hide();
           $('#TRstudentcode').hide();
           
           fngetbatchcode("4");


           $('#ddlbatch').bind('change', function () {
               $('#ddlclass').val("0");

               if ($(this).val() != "0") {
                   fngetStandard($('#ddlbatch option:selected').text());
               }

           });

         



           $('#ddlclass').bind("change", function () {
               if ($(this).val() != "0") {
                   fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                   fngetsem_();
               }
           });


       });

       function fngetsem_() {
           debugger;
           $.ajax({
               type: "POST",
               url: "MarksEntry.aspx/fngetsem_",
               data: "{BatchCode:'" + $('#ddlbatch option:selected').val() + "',strclass:'" + $('#ddlclass option:selected').val() + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d.length > 0 || msg.d[0] != "") {
                       $('#ddlsemester').children('option').remove();
                       $("#ddlsemester").append('<option value="0">Select</option>');
                       for (var i = 0; i < msg.d.length; i++) {
                           $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                       }

                   }


               },
               error: function (msg) {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                   });
                   return;
               }
           });

       }

       function Fninsert() {
           debugger;
           $('#wait').show();
           document.getElementById("btnsubmit").disabled = true;
            
           $.ajax({
               type: "post",
               url: "StudentsRemarksEntryForResult.aspx/datainformation",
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
                url: "StudentsRemarksEntryForResult.aspx/InsertupdateDetails",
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
                               tds += "<td style='width:6%;'align='center'>";
                               tds += count;
                               tds += "</td>";
                               break;
                           case 1:
                               tds += "<td style='width:10%;'align='left' >";
                               tds += msg.d[z].StudentCode; //   student code
                               tds += "</td>";
                               break;
                           case 2:
                               tds += "<td style='width:7%;'align='left' >";
                               tds += msg.d[z].AC; // roll no

                               tds += "</td>";
                               break;
                           case 3:
                               tds += "<td style='width:18%;'align='left'>";
                               tds += msg.d[z].Name;
                               tds += "</td>";
                               break;
                           //                                
                           case 4:
                               tds += "<td style='width:20%;'align='center' >";
                               //tds += "<select class='form-control input-sm ddlProgress' type='select' name='category1' id='ddlProgress_" + count + "' onchange='GetGroups(this);' style='width:80%;'>";
                               tds += "<select class='form-control input-sm ddlProgress' type='select' name='category1' id='ddlProgress_" + count + "'  style='width:80%;'>";
                               //To Append Value From DB
                               if ($('input[name=inputRadion]:checked').val() != "1") {
                                   if (msg.d[z].BookName != "") {
                                       tds += "<option >" + msg.d[z].BookName + "</option>";
                                   }
                                   else {
                                       tds += "<option >Select  </option>";
                                   }
                               }
                               else {
                                   tds += "<option >Select  </option>";
                               }
                               populateddlProgress(count);
                               tds += "</select>";
                               tds += "</td>";
                               break;

                           case 5:
                               tds += "<td style='width:20%;'align='center' >";
                               //  tds += "<select class='form-control input-sm ddlInterest' type='select' name='category2' id='ddlInterest_" + count + "' onclick='GetGroups(this);' style='width:80%;'>";
                               tds += "<select class='form-control input-sm ddlInterest' type='select' name='category2' id='ddlInterest_" + count + "'   style='width:80%;'>";
                               //To Append Value From DB
                               if ($('input[name=inputRadion]:checked').val() != "1") {
                                   if (msg.d[z].CompanyExpense_Name != "") {
                                       tds += "<option >" + msg.d[z].CompanyExpense_Name + "</option>";
                                   }
                                   else {
                                       tds += "<option >Select  </option>";
                                   }
                               }
                               else {
                                   tds += "<option >Select  </option>";
                               }
                               populateddlInterest(count);
                               tds += "</select>";
                               tds += "</td>";
                               break;

                           case 6:

                               tds += "<td style='width:20%;'align='center' >";
                               //                               tds += "<select class='form-control input-sm ddlImprovement' type='select' name='category3' id='ddlImprovement _" + count + "' onclick='GetGroups'(this);' style='width:80%;'>";
                               //To Append Value From DB
                               tds += "<select class='form-control input-sm ddlImprovement' type='select' name='category3' id='ddlImprovement_" + count + "'  style='width:80%;'>";
                               // tds += "<option >Select  </option>";
                               if ($('input[name=inputRadion]:checked').val() != "1") {
                                   if (msg.d[z].CompanyAddress != "") {
                                       tds += "<option >" + msg.d[z].CompanyAddress + "</option>";
                                   }
                                   else {
                                       tds += "<option >Select  </option>";
                                   }
                               }
                               else {
                                   tds += "<option >Select  </option>";
                               }
                               populateddlImprovement(count);
                               tds += "</select>";
                               tds += "</td>";
                               break;

                           case 7:
                               debugger;
                               tds += "<td style='width:7%;'align='center' >";
                               //tds += "<input  type='submit' name='button' id='buttonsubmit' value='Save' class='btn btn-success' onclick='insertupdateremark(" + msg.d[z].StudentCode  +")'>";
                               tds += "<a name='button' href='#' id='buttonsubmit' value='Save' class='btn btn-success' onclick='insertupdateremark(" + msg.d[z].StudentCode + "," + count + ")'>SAVE</a>";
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




       function insertupdateremark(code,ctno) {
           debugger;
           //var vikucode = code.split('_');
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
                              var viku = ctno;

                              pro = $("#ddlProgress_" + viku + "")[0].value;
                              intrest = $("#ddlInterest_" + viku + "")[0].value;
                              improvement = $("#ddlImprovement_" + viku + "")[0].value;
                               //if (pro != "" && intrest != "" && improvement != "" && pro != "Select" && intrest != "Select" && improvement != "Select") {

                              if (pro != "" || pro != "Select" || intrest != "Select" || improvement != "Select" || improvement != "") {

                                   debugger;

                                   $.ajax({
                                       type: "POST",
                                       data: "{code:'" + code + "',pro:'" + pro + "',intrest:'" + intrest + "',improvement:'" + improvement + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',standard:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',Semester:'" + $('#ddlsemester option:selected').val() + "'}",
                                       url: "StudentsRemarksEntryForResult.aspx/insertremark",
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

       function populateddlProgress(NO) {
           debugger;

           $.ajax({
               type: "POST",
               data: "{Category:0}",
               url: "StudentsRemarksEntryForResult.aspx/GetGroupNames",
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
               url: "StudentsRemarksEntryForResult.aspx/GetGroupNames1",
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
               url: "StudentsRemarksEntryForResult.aspx/GetGroupNames2",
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
               url: "StudentsRemarksEntryForResult.aspx/GetGroupNames",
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
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       EXAMINATION >> STUDENTS REMARKS ENTRY FOR RESULTS</span>--%>

<div class="header" style="padding-left:0px;color:White;"><center>
<input id="rbtnew" value="1" name="inputRadion" type="radio" onclick="OnRadioClick(this);" checked="checked" class="inputRadio" />&nbsp;&nbsp;ADD
<input id="rbtexisting" value="2" name="inputRadion" type="radio" onclick="OnRadioClick(this);"  class="inputRadio" />&nbsp;&nbsp;UPDATE
</center></div>

<div class="form">
 <table class="data-table" width="100%" id="table1">

 <tr>
   <td class="Label" align="right" style="width: 40%;">
        Section &nbsp;&nbsp;
     </td>
        <td style="width: 184px">
         <select id="ddlbatch" style="width: 150px;">
           <option value="0">Select</option>
           </select>
          </td>
          <td class="Label" align="left" style="width: 100px;">
        Standard &nbsp;&nbsp;
     </td>
        <td style="">
         <select id="ddlclass" style="">
           <option value="0">Select</option>
           </select>
          </td>
        </tr>        

        <tr>
   <td class="Label" align="right" style="width: 40%;">
        Division &nbsp;&nbsp;
     </td>
        <td style="">
         <select id="ddldivision" style="">
           <option value="0">Select</option>
           </select>
          </td>
           <td class="Label" align="left" style="width: 100px;">
                    Semester
                </td>
                <td colspan="3" align="left">
                    <select id="ddlsemester">
                       <option value="3">FIRST UNIT</option>
                        <option value="1">FIRST TERM</option>
                        <%--<option value="4">SECOND UNIT</option>
                        <option value="2">SECOND TERM</option>--%>
                    </select>
                </td>
          </tr>


         <tr id='TRstudentcode'>
    <td class="Label" align="right" style="width: 40%;">
        Student Code &nbsp;&nbsp;
     </td>
        <td style="width: 184px">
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
   <table id="autocompleteTable" align="center" style="width: 90%;" class="data-table">
<tr>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Sr No.</b>
</td>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Student Code</b>
</td>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Roll No</b>
</td>
<td style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB;" align="left">
<b>Student Name</b>
</td>


<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Special Progress</b>
</td >
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Interest/Hobbies</b>
</td>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Improvement </b>
</td>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b> </b>
</td>
<%--<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Remarks</b>
</td >
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Conduct/Hobbies</b>
</td>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
<b>Applicant/General Observation</b>
</td>
<td  style="width: 10px;font-weight:bold; font-style:Book Antiqua; color: #2A11CB; ">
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

