<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RoomAndBedVacancyStatus.aspx.cs" Inherits="Hostel_RoomAndBedVacancyStatus" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript" language="javascript">

    $(document).ready(function () {

        displayroom();


    });


       function displayroom() {
           debugger;
           $.ajax({
               type: "POST",
               data: "{}",
               url: "RoomAndBedVacancyStatus.aspx/displayroom",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if ((msg.d.length > 0)) {

                       $('#txtRoomNo').children('option').remove();
                       $("#txtRoomNo").append("<option value='0'>--SELECT--</option>");
                       for (var i = 0; i < msg.d.length; i++)
                           $('#txtRoomNo').append("<option>" + (msg.d[i].RMNo) + "</option>");



                   }
               },
               error: function (msg) {
                   debugger;
                   jAlert('RoomNo cannot be added.Try again.', 'Error Message', function (r) {
                       $('#txtRoomNo').focus();
                   });

                   return;
               }


           });
       }

       function btnSubmit() {
           debugger;
           $.ajax({
               type: "POST",
               data: "{RoomNo:'" + $("#txtRoomNo option:selected").text() + "'}",
               url: "RoomAndBedVacancyStatus.aspx/Roomstatus",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   $('#tableUpdation').find("tbody").empty();
                    var Data = JSON.parse(msg.d);
                   $.each(Data, function (index, obj) {
                       debugger;
                       $('#tableUpdation').show();
                       $("#tableUpdation").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.RoomNo + "</td><td>" + obj.MaximumStudent + "</td><td>" + obj.booked+ "</td><td>" + obj.vacancy + "</td></tr>");
                   });

               },
               error: function (msg) {
                   debugger;
                   jAlert('Error unable to add product type', 'Information Message', function (r) {

                   });
                   return;

               }
           });
       }






</script>
 <input type="hidden" id="HiddenCode" enableviewstate="true" />
        <span style="color:maroon; font-family:Book Antiqua; font-size:medium;" id="SpanTitle">
        Hostel >>Room & Bed Vacancy Status</span>
        <table style="width: 100%; font-family: Book Antiqua; " class="table table-bordered" id="tableAddition" align="center" border="0">
        <tr>
           <td></td><td></td>
             <td style="vertical-align: middle; text-align: right; width: 25%;">
               Room  No:
            </td>
            <td>
              <select id="txtRoomNo" style="width: 140px;" name="D1">
                 <option value="0">Select</option>
                 </select>
            </td>
        </tr>
           <tr>
                 <td  colspan="5" style="text-align: center;">
                 <input type="button" class="btn btn-primary btn-sm" id="btnsubmit" onclick="btnSubmit()" value="SUBMIT" />
                 <input type="button" class="btn btn-primary btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
              </td>
        </tr>

        </table>
         <table style="width: 90%; font-family: Book Antiqua; " class="table table-bordered" id="tableUpdation" align="center" border="0">
        <thead>
            <tr>
                <td>
                    Sr.No
                </td>
              <td>
                   Room No
                </td>
                 <td>
                   Total Bed for student
                </td>
                 <td>
                  Booked
                </td>
                <td>
                 Vacancy
                </td>
                 </tr>
        </thead>
        <tbody>
        </tbody>
    </table>




</asp:Content>

