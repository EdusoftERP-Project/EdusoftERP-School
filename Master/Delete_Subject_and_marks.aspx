<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Delete_Subject_and_marks.aspx.cs" Inherits="Master_Prelimnary_master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            fnget_standard_for_exammaster();
         ///   fnget_sem_forselection();
        
           
        });

        function fnget_sem_forselection() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Prelimnary_master.aspx/fnget_sem_forselection",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#set_sem").empty();
                    $('#set_sem').append(msg.d[0].Name);
                },
                error: function (msg) {
                    jAlert('Somthing went wrong!!', 'Error Message', function (r) {
                    });
                }


            });
        }
        function fnget_standard_for_exammaster() {
            debugger;
            $.ajax({
                type: "POST",
                url: "Delete_Subject_and_marks.aspx/fnget_standard_examheader",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlclass").empty();
                    $("#ddlclass").append("<option value='0'>SELECT STANDARD</option>");
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlclass").append("<option  value='" + (msg.d[i].Name).toUpperCase() + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                    }
                },
                error: function (msg) {
                    jAlert('create subject', 'Error Message', function (r) {
                    });
                }


            });
        }
   
   
        function fngetSemster() {
            fngetSemster_evolutionhead();
            debugger;
            
            $.ajax({
                type: "POST",
                url: "Delete_Subject_and_marks.aspx/fngetSemster",
                data: "{std:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddl_from_semster").empty();
                    $("#ddl_to_semster").empty();
                   
                    for (var i = 0; i < msg.d.length; i++) {
                        if (msg.d[i].isbounced==1) {
                            $("#ddl_from_semster").append("<option  value='" + (msg.d[i].ID)+ "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                        else {

                            $("#ddl_to_semster").append("<option  value='" + (msg.d[i].ID) + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                        
                    }
                },
                error: function (msg) {
                    jAlert('create subject', 'Error Message', function (r) {
                    });
                }


            });
           
        }
       
        
   
        function deletesubjectmaster() {
            debugger;

            $.ajax({
                type: "POST",
                url: "Delete_Subject_and_marks.aspx/deletesubjectmaster",
                data: "{std:'" + $('#ddlclass option:selected').text() + "' ,sem_from:" + $('#ddl_from_semster option:selected').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    for (var i = 0; i < msg.d.length; i++) {
                        if (msg.d[i].ID > 0) {
                            

                            jAlert(' Subject Master of Standard  ' + $('#ddlclass option:selected').text()+ ' - '+ $('#ddl_from_semster_evoltion option:selected').text() + ' Has Been Deleted  ', 'Error Message', function (r) {
                            });
                        }
                        else {

                            jAlert('Please Confirm Marks Entry Also Delete or  Technical Error Contact To Admin', 'Error Message', function (r) {
                            });
                        }

                    }
                },
                error: function (msg) {
                    jAlert(' Something  Went To Wrong !!!', 'Error Message', function (r) {
                    });
                }


            });
            fngetSemster();
        }
   
    
  
    
   
        

    </script>
  <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      
 Examination >> SEMSTER WISE SUBJECT MASTER DELETE </span>
   
    
   
      <div id="subjectmastertransfer" >
    <table  class="table table-condensed table-bordered data-table" align="center" style="width:60%;  font-family:Book Antiqua">
 <tr class="header">
    <td colspan="2" align="center">
    <b> SUBJECT MASTER DELETE
    </b></td></tr>
    <tr>
     <td class="Label" align="center"> <label> SELECT STANDARD  </label> &nbsp;&nbsp</td>
    
     
        <td class="Label" align="center"> <label>SELECT SEMESTER </label> &nbsp;&nbsp</td>
   
    </tr>
        <tr>
    
     <td align="center"> 
      <select id="ddlclass" style="width: 150px;" name="D1" class="form-control input-sm" onchange="fngetSemster()">
                        <option value="0">Select</option>
                    </select>
     </td>
     
    
   <td align="center"> 
         <select id="ddl_from_semster" style="width: 150px;" name="D1" class="form-control input-sm" >
                        <option value="0">Select</option>
                    </select>
 </td>
    </tr>
    <tr>
    <td colspan="2" align="center">
     <button  class="btn btn-primary" id="Button2" value="Submit" type="button" onclick=deletesubjectmaster(); >Delete</button></td></tr>
    </table>
    
    </div>
       <div id="testheadertransfer"  style="display:none;" ><%-- --%>
    <table  class="table table-condensed table-bordered data-table" align="center" style="width:60%;  font-family:Book Antiqua">
 <tr class="header">
    <td colspan="2" align="center">
    <b> EVOLUTION HEAD TRANSFER TO SEMESTER
    </b></td></tr>
    <tr>
     <td class="Label" align="center"> <label>SEMESTER FROM</label> &nbsp;&nbsp</td>
    
     
        <td class="Label" align="center"> <label>SEMESTER TO</label> &nbsp;&nbsp</td>
   
    </tr>
        <tr>
    
     <td align="center"> 
     <select id="ddl_from_semster_evoltion" style="width: 150px;" name="D1" class="form-control input-sm" >
                        <option value="0">Select</option>
                    </select>
     </td>
     
    
   <td align="center"> 
    <select id="ddl_to_semster_evoltion" style="width: 150px;" name="D1" class="form-control input-sm" >
                        <option value="0">Select</option>
                    </select></td>
    </tr>
    <tr>
    <td colspan="2" align="center">
     <button  class="btn btn-primary" id="Button2" value="Submit" type="button" onclick=insert_evolutionhead(); >Submit</button></td></tr>
    </table>
    
    </div>
   
    

   <div id="set_sem"  style="display:none;" ><%-- style="display:none;" --%>
      
       </div>
      <div align="center" id="wait_" style="display: none;">
            <div style="text-align: center; width:31%; vertical-align: middle; font-family: Verdana; color: Blue;
                position: absolute; top: 30%; height:35%; left: 56%; margin-left: 103px; font-size: small;
                background-color: #fefefe" id="dvProgress" runat="server">
               <img src="../images/4V0b.gif" style="vertical-align: middle" alt="Processing" />
            </div>
        </div>

          <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="Div2" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

