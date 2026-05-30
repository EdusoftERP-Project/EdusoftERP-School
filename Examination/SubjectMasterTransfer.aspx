<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" %>

<script runat="server">

</script>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
   <style>
    .hidetr { display: none; }

.blink-color {
    animation: blinkColor 1.2s infinite;
}

@keyframes blinkColor {
    0%   { color: red; opacity: 1; }
    50%  { color: blue; opacity: 0; }
    100% { color: green; opacity: 1; }
}
</style>
    <script type="text/javascript">
        $(document).ready(function () {
            fnget_standard_for_exammaster();
            fnget_sem_forselection();

            document.querySelectorAll('.hidetr').forEach(function (row) {
                debugger;
                row.classList.remove('hidetr');
            });
         
            <%--var Userpp = '<%= Session["UserName"] %>';

            if (Userpp.toLowerCase() === "superadmin") {
                document.querySelectorAll('.hidetr').forEach(function (row) {
                    debugger;
                    row.classList.remove('hidetr');
                });
            }--%>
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
                url: "Prelimnary_master.aspx/fnget_standard_examheader",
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

                    var selectvalue = $('#academic_year').val();
                    var Htmlacadmic = $("#academic_year").html();
                    $("#ddl_from_year_evoltion").empty();
                    $("#ddl_to_year_evoltion").empty();
                    $("#ddl_from_year").empty();
                    $("#ddl_to_year").empty();
                    Htmlacadmic = Htmlacadmic.replace('"' + selectvalue + '"', '"' + selectvalue + '" selected');
                    $("#ddl_from_year_evoltion").append(Htmlacadmic);
                    $("#ddl_to_year_evoltion").append(Htmlacadmic);
                    $("#ddl_from_year").append(Htmlacadmic);
                    $("#ddl_to_year").append(Htmlacadmic);
                },
                error: function (msg) {
                    jAlert('create subject', 'Error Message', function (r) {
                    });
                }


            });
        }
   
   
        function fngetSemster() {
            debugger;
            if ($('#ddlclass').val() == "0") {
                jAlert('Please Select Standerd', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                }
                );
            }
            fngetSemster_evolutionhead();
        
            
            $.ajax({
                type: "POST",
                url: "Prelimnary_master.aspx/fngetSemster",
                data: "{std:'" + $('#ddlclass option:selected').text() + "',from_year:'" + $('#ddl_from_year option:selected').val() + "',to_year:'" + $('#ddl_to_year option:selected').val() + "'}",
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
        function fngetSemster_evolutionhead() {
            debugger;
           
            $.ajax({
                type: "POST",
                url: "Prelimnary_master.aspx/fngetSemster_evolutionhead",
                data: "{std:'" + $('#ddlclass option:selected').text() + "',from_year:'" + $('#ddl_from_year_evoltion option:selected').val() + "',to_year:'" + $('#ddl_to_year_evoltion option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddl_from_semster_evoltion").empty();
                    $("#ddl_to_semster_evoltion").empty();

                    for (var i = 0; i < msg.d.length; i++) {
                        debugger;
                        if (msg.d[i].isbounced == 1) {
                            $("#ddl_from_semster_evoltion").append("<option  value='" + (msg.d[i].ID) + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                        else {

                            $("#ddl_to_semster_evoltion").append("<option  value='" + (msg.d[i].ID) + "'>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }

                    }
                },
                error: function (msg) {
                    jAlert('create subject', 'Error Message', function (r) {
                    });
                }


            });
        }
        function insert_subjectmaster() {
            debugger;
            
            $.ajax({
                type: "POST",
                url: "Prelimnary_master.aspx/insert_subjectmaster",
                data: "{std:'" + $('#ddlclass option:selected').text() + "' ,sem_from:" + $('#ddl_from_semster option:selected').val() + ",sem_to:" + $('#ddl_to_semster option:selected').val() + ",from_year:'" + $('#ddl_from_year option:selected').val() + "',to_year:'" + $('#ddl_to_year option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                   
                    for (var i = 0; i < msg.d.length; i++) {
                        if (msg.d[i].ID > 0) {
                            jAlert(' Subject Master Transfer to ' + $('#ddl_from_semster option:selected').text() + ' to  ' + $('#ddl_to_semster option:selected').text() + '', 'Error Message', function (r) {
                            });
                        }
                        else {

                            jAlert(' Technical Error Contact To Admin', 'Error Message', function (r) {
                            });
                        }

                    }
                },
                error: function (msg) {
                    jAlert('create subject', 'Error Message', function (r) {
                    });
                }


            });
            fngetSemster();
        }
   
        function insert_evolutionhead() {
            debugger;

            $.ajax({
                type: "POST",
                url: "Prelimnary_master.aspx/insert_evolutionhead",
                data: "{std:'" + $('#ddlclass option:selected').text() + "' ,sem_from:" + $('#ddl_from_semster_evoltion option:selected').val() + ",sem_to:" + $('#ddl_to_semster_evoltion option:selected').val() + ",from_year:'" + $('#ddl_from_year_evoltion option:selected').val() + "',to_year:'" + $('#ddl_to_year_evoltion option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    for (var i = 0; i < msg.d.length; i++) {
                        if (msg.d[i].ID > 0) {
                            //jAlert(' Evoltuon Head Transfer ', 'Error Message', function (r) {
                            //});

                            jAlert(' Evoltuon Head Transfer to ' + $('#ddl_from_semster_evoltion option:selected').text() + ' to  '  + $('#ddl_to_semster_evoltion option:selected').text() + '', 'Error Message', function (r) {
                            });
                        }
                        else {

                            jAlert(' Technical Error Contact To Admin', 'Error Message', function (r) {
                            });
                        }

                    }
                },
                error: function (msg) {
                    jAlert('create subject', 'Error Message', function (r) {
                    });
                }


            });
            fngetSemster();
        }
   
        function fninsert_test_header() {
            debugger;
            var array = [];
            $("input:checkbox[name=checkbox_semforselection]:checked").each(function () {

                array.push($(this).val());
            });

            console.log(array.join(", "));
            var gardesubject = array.join(", ");
            array = [];
            $("input:checkbox[name=checkbox_semforselection]:checked").each(function () {

                array.push($(this).val());
            });
            var displaysubject = array.join(", ");
            $.ajax({



                type: "POST",
                url: "Prelimnary_master.aspx/inserttestheader",
                //data: "{std:'" + $('#ddlclass option:selected').text() + "',subject_code_grade:'" + gardesubject + "',subject_code_display:'" + displaysubject + "' }",
                data: "{subject_code_grade:'" + gardesubject + "'}",

                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (msg.d == "100") {
                        jAlert('Grade  updated Successfully', 'Information Message');
                        fnget_subject($('#ddlclass option:selected').text());
                    }


                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#ddlbatch').focus(); });
                }
            });
        }
    
  
    
   
        

    </script>
  <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
      
 Examination >> Subject Master Transfer</span>
   
    
    <div class="form"   id="workingday">
    <table id="table1" class="table table-bordered table-condensed" style="width:50%; font-family:Book Antiqua">

  <%--  <tr align="center">
    <td class="Label" align="right">Standard&nbsp;&nbsp</td>
   
              <td class="Label" align="left" colspan="1">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm" onchange="fngetSemster()">
                        <option value="0">Select</option>
                    </select>
                </td>
    </tr>--%>
    </table>

  
    </div>
       <div id="testheadertransfer"  style="display:none;"><%-- style="display:none;" --%>
    <table  class="table table-condensed table-bordered data-table" align="center" style="width:60%;  font-family:Book Antiqua">
 <tr class="header">
    <td colspan="2" align="center">
    <b> EVOLUTION HEAD TRANSFER TO SEMESTER
    </b></td></tr>
         <tr class="hidetr">
     <td class="Label" align="center"> <label>YEAR FROM</label> &nbsp;&nbsp</td>
    
     
        <td class="Label" align="center"> <label>YEAR TO</label> &nbsp;&nbsp</td>
   
    </tr>
        <tr class="hidetr">
    
     <td align="center"> 
     <select id="ddl_from_year_evoltion" style="width: 150px;" name="D1" class="form-control input-sm" onchange="fngetSemster()">
                        <option value="0">Select</option>
                    </select>
     </td>
     
    
   <td align="center"> 
    <select id="ddl_to_year_evoltion" style="width: 150px;" name="D1" class="form-control input-sm" onchange="fngetSemster()">
                        <option value="0">Select</option>
                    </select></td>
    </tr>


    <tr >
     <td class="Label" align="center"> <label>SEMESTER FROM</label> &nbsp;&nbsp</td>
    
     
        <td class="Label" align="center"> <label>SEMESTER TO</label> &nbsp;&nbsp</td>
   
    </tr>
        <tr >
    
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
     <div id="subjectmastertransfer" >
    <table  class="table table-condensed table-bordered data-table" align="center" style="width:60%;  font-family:Book Antiqua">
 <tr class="header">
    <td colspan="2" align="center">
    <b> SUBJECT MASTER TRANSFER TO SEMESTER
    </b></td></tr>
        <tr align="center">
<td class="Label" align="center" style="width:50%;">
    <label style="margin-right:10px;">STANDARD : </label>
    <select id="ddlclass" style="width:150px; display:inline-block;" 
            class="form-control input-sm" onchange="fngetSemster()">
        <option value="0">Select</option>
    </select>
</td>
   
              <td class="Label" align="center" colspan="1" style="width:50%;">
                     <span class="blink-color"><b  style="
    font-size: 17px;
    font-family: initial;
    text-transform: capitalize;
">Please select the standard to transfer the subjects.</b></span>
                </td>
    </tr>
         <tr class="hidetr">
     <td class="Label" align="center"> <label>YEAR FROM</label> &nbsp;&nbsp</td>
    
     
        <td class="Label" align="center"> <label>YEAR TO</label> &nbsp;&nbsp</td>
   
    </tr>
        <tr class="hidetr">
    
     <td align="center"> 
     <select id="ddl_from_year" style="width: 150px;" name="D1" class="form-control input-sm" onchange="fngetSemster()">
                        <option value="0">Select</option>
                    </select>
     </td>
     
    
   <td align="center"> 
    <select id="ddl_to_year" style="width: 150px;" name="D1" class="form-control input-sm" onchange="fngetSemster()">
                        <option value="0">Select</option>
                    </select></td>
    </tr>
    <tr>
     <td class="Label" align="center"> <label>SEMESTER FROM</label> &nbsp;&nbsp</td>
    
     
        <td class="Label" align="center"> <label>SEMESTER TO</label> &nbsp;&nbsp</td>
   
    </tr>
        <tr>
    
     <td align="center"> 
     <select id="ddl_from_semster" style="width: 150px;" name="D1" class="form-control input-sm" >
                        <option value="0">Select</option>
                    </select>
     </td>
     
    
   <td align="center"> 
    <select id="ddl_to_semster" style="width: 150px;" name="D1" class="form-control input-sm" >
                        <option value="0">Select</option>
                    </select></td>
    </tr>
    <tr>
    <td colspan="2" align="center">
     <button  class="btn btn-primary" id="Button2" value="Submit" type="button" onclick=insert_subjectmaster(); >Submit</button></td></tr>
    </table>
    
    </div>
    

   <div id="set_sem" style="display:none;"><%-- style="display:none;" --%>
      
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

