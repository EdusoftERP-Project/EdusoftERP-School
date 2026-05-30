<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="OrganisationMaster.aspx.cs" Inherits="Master_OrganisationMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        debugger;
        $(document).ready(function () {
            debugger;
            <%--$('#trexpdate').hide();

            var Userpp = '<%=Session["New_UserName_forDisplay"]%>';
            if (Userpp == "Superadmin") {
                debugger;
                $('#trexpdate').show();

            }
            else {

                $('#trexpdate').hide();
            }--%>




            $('#txtExpDate').mask("99/99/9999", { placeholder: "DD/MM/YYYY" });
            $('#txtExpDate')[0].value = fngetDate();

            //          $('#txtorgid').focus();
            fndisabletable("0");

            $('#rbtnew').bind("click", function () {

                if ($('input[name=radiobutton]:checked').val() == "1") {

                    fndisabletable("0");
                }
            });

        });
            
        
             function fninsert() {
                 debugger;
                    if($('#txtorgname').val()=="0"){
                        jAlert('Please enter Orgainisation Name', 'Information Message', function(r) {
                            $('#txtorgname').focus();
                        });
                        return;
                    }
         
                        if($('#txtschoolregistration')[0].value=="1")
                    {
                        jAlert('Please enter School Registration Number', 'Information Message', function(r) {
                            $('#txtschoolregistration').focus();
                        });
                        return;
                        }
                         if($('#txttrust')[0].value=="")
                    {
                        jAlert('Please enter Trust Name', 'Information Message', function(r) {
                            $('#txttrust').focus();
                        });
                        return;
                    }


                    var phone = $('#txtteleno')[0].value;
                    var ListDetails = [
                        
                       $('#txtorgid')[0].value,
                       $('#txtorgname')[0].value,
                       $('#txtorgadd')[0].value,
                       $('#txtteleno')[0].value,
                       $('#txtaltno')[0].value,
                       $('#txtfaxno')[0].value,
                       $('#txtemailid')[0].value,
                       $('#txtservicetax')[0].value,
                       $('#txtrate')[0].value,
                       $('#txtschoolregistration')[0].value,
                       $('#txtlocation')[0].value,//10
                       $('#txttrust')[0].value,
                       $('#txtlink')[0].value,
                       $('input[name=radiobutton]:checked').val(),
                       $('#txtindexnumber')[0].value,
                       $('#txtmedium')[0].value,
                       $('#txtExpDate')[0].value,
                       $('#txtaccountname')[0].value,
                       $('#txtaccountmob')[0].value,
                       $('#txtvendor')[0].value,
                       $('#txtsupportno1')[0].value,
                       $('#txtsupportno2')[0].value,
                       $('#txtcccountmsgemail')[0].value,
                       $('#txtsupportemail')[0].value,
                       $('#txtcomplaintemail')[0].value,
                       $('#txtcomplaintmob')[0].value,
                       $('#txtMedium')[0].value,
                       $('#txtindexno')[0].value
                       ];
                       
                        var jsonText = JSON.stringify({ ilist: ListDetails });
                        
                        $.ajax({
                        type: "POST",
                        data: jsonText,
                        url: "OrganisationMaster.aspx/InsertupdateBatchDetails",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function(msg) 
                        {
                            if (msg.d != "") 
                            {
                                if (msg.d != "Error") 
                                {
                                    switch (msg.d) 
                                    {
                                        case "150":
                                            jAlert('Organisation details already exists.','Information Message', function(r)
                                            {
                                                $('#btnsubmit').prop('disabled',null);
                                                $('#txtorgid').focus();
                                            });
                                            break;
                                        case "100":
                                            jAlert('Organisation details inserted.', 'Information Message', function(r) 
                                            {
                                                $('#btnsubmit').prop('disabled','disabled');
                                                $('#txtorgid').prop('disabled', 'disabled');
                                                location.reload("OrganisationMaster.aspx");
                                            });
                                            break;
                                        case "50":
                                            jAlert('Organisation details updated.', 'Information Message', function(r)
                                            {                                    
                                                $('#btnsubmit').prop('disabled','disabled');
                                                $('#txtorgid').focus();
                                                location.reload("OrganisationMaster.aspx");
                                            });
                                            break;
                                        default:
                                            jAlert('Organisation details not updated.', 'Information Message', function(r) 
                                            {
                                            });
                                            break;
                                    }
                                }
                                else 
                                {
                                    jAlert('Error occured while inserting Section details', 'Error Message', function(r) 
                                    {
                                    });
                                    return;
                                }
                            }
                            else 
                            {
                                jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) 
                                {
                                });
                                return;
                            }
                        },
                        error: function(msg) 
                        {
                            jAlert('Error Description:' + msg.d, 'Error Message', function(r) 
                            {
                            });                    
                            return;
                        }
                    });
                        
        }

        function OnRadioClick(ratio)
                {
                 debugger;
                $('#table1 input:text').each(function(index) 
                    {
                   var textbox = $(this)[0];
                        if (textbox.alt == "")
                            textbox.value = "";
                        else
                            textbox.value = "0.00";
                    });            

                    $('#txtservicetax')[0].textContent="0.00";
                    $('#txtrate')[0].textContent = "0.00";
                     $('#txtschoolregistration')[0].value="1";
                    $('#txtlocation')[0].value = "";
                     $('#txttrust')[0].value="";
                    var Access = '<%= Session["Access"] %>';
                    if(Access.toLowerCase()=="f" ||Access.toLowerCase()=="m")
                        $('#btnsubmit').prop('disabled', null);
                    $('#txtorgadd').prop("disabled",null);
                    $('#txtfaxno').prop("disabled", null);

                    $('#txtExpDate').prop("disabled", null);
                    $('#txtaccountname').prop("disabled", null);
                    $('#txtaccountmob').prop("disabled", null);
                    $('#txtvendor').prop("disabled", null);

                    $('#txtsupportno1').prop("disabled", null);
                    $('#txtsupportno2').prop("disabled", null);
                    $('#txtcccountmsgemail').prop("disabled", null);
                    $('#txtsupportemail').prop("disabled", null);
                    $('#txtcomplaintemail').prop("disabled", null);
                    $('#txtcomplaintmob').prop("disabled", null);

                    $('#txtteleno').prop("disabled",null);
                    $('#txtaltno').prop("disabled",null);
                     $('#txtemailid').prop("disabled",null);
                     $('#txtlink').prop("disabled", null);
                     $('#txtmedium').prop('disabled', null);
                     $('#txtindexnumber').prop('disabled', null);
                     $('#txtschoolregistration').prop('disabled', null);
                     $('#txtlocation').prop('disabled', null);
                     $('#txtMedium').prop('disabled', null);
                     $('#txtindexno').prop('disabled', null);
                    $('#txtorgadd')[0].value="";            
                    $('#txtteleno')[0].value="";
                    $('#txtaltno')[0].value="";
                    $('#txtfaxno')[0].value="";
                    $('#txtemailid')[0].value = "";
                    $('#txtmedium')[0].value = "";
                    $('#txtindexnumber')[0].value = ""; 
                    $('#txtservicetax')[0].textContent="0.00";
                    $('#txtrate')[0].textContent = "0.00";
                     $('#txtschoolregistration')[0].value="";
                    $('#txtlocation')[0].value= "";
                    $('#txttrust')[0].value = "";
                    $('#txtmedium')[0].value = "";
                   $('#txtindexnumber')[0].value = "";  
                    if (ratio.value == "2") 
                {
                    $('#rbtexisting').attr('checked','checked');
                    $('#txtorgid').prop('disabled', 'disabled');
                    $('#txtorgadd').prop('disabled', 'disabled');
                    $('#rbtnew').prop('checked',null);                
                    $('#table1').hide();
                    $('#autocompleteTable').show();
                    fnGetExistingDetails("0");
                    $('#btnsubmit')[0].value="Update"; 
                    if($('input[name=radiobutton]:checked').val()=="2")
                    {
                        $('#txtorgname').focus();
                    }
                }
                else
                {
                    $('#btnsubmit')[0].value="Submit";
                    $('#rbtnew').attr('checked','checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#table1').show();
                    $('#autocompleteTable').hide();
                    $('#txtorgname').focus();
                    
                }
                    $('#btnsubmit').prop('disabled',null);
                   
                }
        
         function fnGetExistingDetails(ID) 
        {
             debugger;
                $.ajax({
                    type: "POST",
                    url: "OrganisationMaster.aspx/GetExistingDetails",
                    data: "{ID:'" + ID + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function(msg) 
                    {
                        if (msg.d.length > 0) 
                    {
                        if(ID=="0")
                        {
                            deleteRow('autocompleteTable');
                           $('#autocompleteTable').show();   
                           addTableRow('#autocompleteTable',msg); 
                           $('#autocompleteTable').show();
                        }   
                        else
                        {
                            //deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }  
                    } 
                    else 
                    {
                        jAlert('Record not found', 'Information Message', function(r) { $('#txtorgadd').focus(); });
                    }
                    },
                    error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { $('#txtorgadd').focus(); }); 
                    }
                });
        }
        function AssignvalueTextBoxes(item) 
        {
         debugger;
         $('#table1').show();

         $('#txtExpDate')[0].value = item.Date;

               $('#txtorgid')[0].value=item.institute;
               $('#txtorgname')[0].value=LTrim(RTrim(item.Name));
               $('#txtorgadd')[0].value=LTrim(RTrim(item.Address));
               $('#txtteleno')[0].value = item.Tele_No;
               $('#txtaltno')[0].value = item.uniform;
               $('#txtfaxno')[0].value=item.Source;
               $('#txtemailid')[0].value=item.Destination;
               $('#txtservicetax')[0].value=item.Stream;
               $('#txtrate')[0].value=item.TermFee;
               $('#txtschoolregistration')[0].value=item.FormNumber;
               $('#txtlocation')[0].value=item.AgencyName;
               $('#txttrust')[0].value = item.DriverName;
               $('#txtlink')[0].value = item.StudentLink;
               $('#txtindexnumber')[0].value = item.Exam;
               $('#txtmedium')[0].value = item.Remark1;
               $('#txtorgadd').focus();
               $('#txtaccountname')[0].value = item.AC;
               $('#txtaccountmob')[0].value = item.AccountNo;
               $('#txtvendor')[0].value = item.vendor;
               $('#txtsupportno1')[0].value = item.subject1;
               $('#txtsupportno2')[0].value = item.subject2;
               $('#txtcccountmsgemail')[0].value = item.subject3;
               $('#txtsupportemail')[0].value = item.subject4;
               $('#txtcomplaintemail')[0].value = item.subject5;
               $('#txtcomplaintmob')[0].value = item.subject6;
               $('#txtMedium')[0].value = item.subject7;
               $('#txtindexno')[0].value = item.subject8;
                   
        }
        
        function addTableRow(jQtable, msg) {
         debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++){   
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Name;                                        
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;
                           case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Tele_No;
                                tds += "</td>";
                                break; 
//                           case 4:
//                                tds += "<td style='width:20%;'align='left' >";
//                                tds += msg.d[z].Destination;
//                                tds += "</td>";
//                                break;    
//                           case 5:
//                                tds += "<td style='width:10%;'align='left' >";
//                                tds += msg.d[z].FormNumber;
//                                tds += "</td>";
//                                break;
                                
//                            case 4:
//                                tds += "<td style='width:10%;'align='left' >";
//                                tds += msg.d[z].AgencyName;
//                                tds += "</td>";
//                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].DriverName;
                                tds += "</td>";
                                break;                                                                 
                           case 5:
                               tds += "<td style='width:20%;'align='left' >";
                               tds += msg.d[z].AC;
                               tds += "</td>";
                               break;
                           case 6:
                               tds += "<td style='width:20%;'align='left' >";
                               tds += msg.d[z].AccountNo;
                               tds += "</td>";
                               break; 
                           case 7:
                               tds += "<td style='width:20%;'align='left' >";
                               tds += msg.d[z].vendor;
                               tds += "</td>";
                               break;
                           case 8:
                               tds += "<td style='width:5%;' align='center'>";
                               var Access = '<%= Session["Access"] %>';
                               if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                   tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].institute + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                               tds += "</td>";
                               break;
//                            case 9:
//                                tds += "<td style='width:5%;'align='center' >";
//                                var Access = '<%= Session["Access"] %>';
//                                if(Access.toLowerCase()=="f")
//                                    tds += "<a href='#' onclick='PromptAlert("+msg.d[z].ID+")' class='table-delete'></a>"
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
        
        function fngetdataOnBatchCodeEnter() {
         debugger;
            $('#autocompleteTable').show();
          deleteRow('autocompleteTable');
            
            var loc_array =$('#txtbookcode')[0].value.split('|');
            $('#txtbookcode')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "OrganisationMaster.aspx/GetExistingdetailOnEnter",
                data: "{BookCode:'" + $('#txtbookcode')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);                            
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    $('#txtbookcode').focus();
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtbookcode').focus();    
                }
            });
        }     
        
        function fndisabletable(code)
        {
         debugger;
            $.ajax({
                type: "POST",
                url: "OrganisationMaster.aspx/Timepass",
                data: "{code:'" + code + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (code == "0")
                        if (msg.d == "50") {
                            jAlert("Organisation Master already created...!", "Information Message");


                            $('#txtExpDate').attr('disabled', 'disabled');

                            $('#txtorgid').attr('disabled', 'disabled');
                            $('#txtorgname').attr('disabled', 'disabled');
                            $('#txtorgadd').attr('disabled', 'disabled');
                            $('#txtteleno').attr('disabled', 'disabled');
                            $('#txtaltno').attr('disabled', 'disabled');
                            $('#txtfaxno').attr('disabled', 'disabled');
                            $('#txtemailid').attr('disabled', 'disabled');
                            $('#txtservicetax').attr('disabled', 'disabled');
                            $('#txtrate').attr('disabled', 'disabled');
                            $('#txtschoolregistration').attr('Enabled', 'Enabled');
                            $('#txtlocation').attr('Enabled', 'Enabled');
                            $('#txttrust').attr('disabled', 'disabled');
                            $('#txtlink').attr('disabled', 'disabled');
                            $('#txtorgid').attr('disabled', 'disabled');
                            $('#txtindexnumber').attr('disabled', 'disabled');
                            $('#txtmedium').attr('disabled', 'disabled');
                            $('#txtorgadd').attr('disabled', 'disabled');
                            $('#txtaccountname').attr('disabled', 'disabled');
                            $('#txtaccountmob').attr('disabled', 'disabled');
                            $('#txtvendor').attr('disabled', 'disabled');
                            $('#txtsupportno1').attr('disabled', 'disabled');
                            $('#txtsupportno2').attr('disabled', 'disabled');
                            $('#txtcccountmsgemail').attr('disabled', 'disabled');
                            $('#txtsupportemail').attr('disabled', 'disabled');
                            $('#txtcomplaintemail').attr('disabled', 'disabled');
                            $('#txtcomplaintmob').attr('disabled', 'disabled');
                            $('#txtschoolregistration').prop('disabled', 'disabled');
                            $('#txtlocation').prop('disabled', 'disabled');
                            $('#txtMedium').attr('disabled', 'disabled');
                            $('#txtindexno').attr('disabled', 'disabled');
                            fnGetExistingDetails(msg.d.length - 1);
                        }
                        else if (msg.d == "100") {
                            jAlert("Organisation Master Not created...!", "Information Message");

                            $('#txtExpDate').attr('Enabled', 'Enabled');

                            $('#txtorgid').attr('Enabled', 'Enabled');
                            $('#txtorgname').attr('Enabled', 'Enabled');
                            $('#txtorgadd').attr('Enabled', 'Enabled');
                            $('#txtteleno').attr('Enabled', 'Enabled');
                            $('#txtaltno').attr('Enabled', 'Enabled');
                            $('#txtfaxno').attr('Enabled', 'Enabled');
                             $('#txtemailid').attr('Enabled', 'Enabled');
                            $('#txtservicetax').attr('Enabled', 'Enabled');
                            $('#txtrate').attr('Enabled', 'Enabled');
                            $('#txtschoolregistration').attr('Enabled', 'Enabled');
                            $('#txtlocation').attr('Enabled', 'Enabled');
                            $('#txttrust').attr('Enabled', 'Enabled');
                            $('#txtlink').attr('Enabled', 'Enabled');
                            $('#txtorgid').attr('Enabled', 'Enabled');
                            $('#txtindexnumber').attr('Enabled', 'Enabled');
                            $('#txtmedium').attr('Enabled', 'Enabled');
                            $('#txtorgid').focus();
                            $('#txtaccountname').attr('Enabled', 'Enabled');
                            $('#txtaccountmob').attr('Enabled', 'Enabled');
                            $('#txtvendor').attr('Enabled', 'Enabled');
                            $('#txtsupportno1').attr('Enabled', 'Enabled');
                            $('#txtsupportno2').attr('Enabled', 'Enabled');
                            $('#txtcccountmsgemail').attr('Enabled', 'Enabled');
                            $('#txtsupportemail').attr('Enabled', 'Enabled');
                            $('#txtcomplaintemail').attr('Enabled', 'Enabled');
                            $('#txtcomplaintmob').attr('Enabled', 'Enabled');
                            $('#txtschoolregistration').attr('Enabled', 'Enabled');
                            $('#txtlocation').attr('Enabled', 'Enabled');
                            $('#txtMedium').attr('Enabled', 'Enabled');
                            $('#txtindexno').attr('Enabled', 'Enabled');
                        }
                },
                error: function (msg) {

                }
            });
        }          
        
    </script>
    <input type="hidden" id="jaanu_my" value="<%= Session["acadmicyear"] %>" />
    <input id="hiddenCode" enableviewstate="true" type="hidden" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Masters  >>  Details About Institution  </span>
    <div class="header" style="color:FloralWhite;font-family:Book Antiqua;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />
        &nbsp;&nbsp;CREATE
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />
        &nbsp;&nbsp;UPDATE</center>
        <%--<input type="radio" id="Radio1" value="3"  name="radio" onclick="onclick()"/>Deletion --%>
    </div>
    <div class="form">
        <table class="data-table" id="table1" style="font-family:Book Antiqua">
            <tr>
                <td class="col-sm-2" style="width: 25%; display:none" align="right">
                    SchoolCode
                </td>
                <td colspan='3'>
                    <input class="form-control input-sm" type="text" style="width: 355px; display:none"  id="txtorgid" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
            </tr>
            <tr>
               <td class="col-sm-2" style="width: 25%;" align="right">
                   School Name
                </td>
                <td colspan='3'>
                    <input class="form-control input-sm" type="text" id="txtorgname" style=" class="form-control input-sm" onfocus="DoFocus(this);"
                        onblur="DoBlur(this);" />
                </td>
            </tr>
                        <tr>
                <td style="width: 25%;" align="right">
                   School  Trust Name
                </td>
                <td colspan='3'>
                    <input type="text" class="form-control input-sm" style="" id="txttrust"  />
                </td>

            </tr>
            <tr>
                <td class="col-sm-2" style="width: 25%;" align="right">
                 School Address
                </td>
                <td colspan='3'>
                    <textarea class="form-control input-sm"  id="txtorgadd"  onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                     cols="70"  rows="4" style=" height:50px" ></textarea>
                </td>
            </tr>
                 <tr>
                <td  class="col-sm-2" align="right">
                    School Registration No
                </td>
                <td class="col-sm-2">
                    <input class="form-control input-sm" type="text" style="width:300px;" id="txtschoolregistration" />
                </td>

                <td align="right" class="col-sm-2" style="width: 153px">
                 <%--  School Location--%>
                    School Board
                </td>
                <td>
                    <input type="text" id="txtlocation" style="width:300px;" class="form-control input-sm" />
                </td>

              <td align="right"class="col-sm-2"style="width:153px; display:none;">
             School Index Number
            </td>
            <td style="display:none;">
            <input type="text"id="txtindexnumber"style="width:174px;"
                    class="form-control input-sm" />
            </td>
            </tr>
             <tr>
         
                 
            <td align="right"class="col-sm-2"style="width:153px; display:none;">
            Medium
            </td>
            <td style="display:none;">
            <input type="text"id="txtmedium"style="width:180px;"class="form-control input-sm"/>
            </td>
            
            </tr>

               <tr style="display:none;">
               <td class="col-sm-2" align="right">
                    GST No
                </td>
                <td class="col-sm-2">
                    <input class="form-control input-sm" type="text" style="width:168px;" id="txtservicetax" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
                <td align="right" class="col-sm-2" style="width: 153px">
                    Rate of %
                </td>
                <td>
                <div class="input-group" style="width:300px;">
                  <input type="text" id="txtrate" style="width:270px;" class="form-control input-sm" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                  <span class="input-group-addon">%</span>
                </div>
                 </td>
            </tr>            
            <tr>
               <td class="col-sm-2" align="right">
                   School Medium
                </td>
                <td class="col-sm-2">
                    <input class="form-control input-sm" type="text" id="txtMedium" style="width:300px;"  onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    />
                </td>
                <td  align="right" class="col-sm-2" style="width: 153px">
                   School Index No.
                </td>
                <td style="width: 152px">
                    <input class="form-control input-sm" style="width:300px;" type="text" id="txtindexno"  onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    />
                </td>
            </tr>
             <tr>
               <td class="col-sm-2" align="right">
                   School Telephone Number
                </td>
                <td class="col-sm-2">
                    <input class="form-control input-sm" type="text" id="txtteleno" style="width:300px;" maxlength="11" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    onkeydown="fnNumericvalidation(this);" />
                </td>
                <td  align="right" class="col-sm-2" style="width: 153px">
                   School Alternate Number
                </td>
                <td style="width: 152px">
                    <input class="form-control input-sm" style="width:300px;" type="text" id="txtaltno" maxlength="11" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>
            <tr>
                  <td align="right" class="col-sm-2" style="width: 153px">
                   School Email ID
                </td>
                <td>
                    <input type="text" id="txtemailid"  class="form-control input-sm" style="width:300px;text-transform:lowercase;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
               <td style="width: 25%;" align="right">
                    School Website
                </td>
                <td colspan='3'>
                    <input type="text" class="form-control input-sm" style="width: 300px;text-transform:lowercase;" id="txtlink" />
                </td>
            </tr>
             <tr>
               <td class="col-sm-2" align="right">
                    Account Manager Name
                </td>
                <td class="col-sm-2">
                    <input class="form-control input-sm" type="text" id="txtaccountname" style="width:300px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"/>
                </td>
                <td  align="right" class="col-sm-2" style="width: 153px">
                   Support Number 1
                </td>
                 <td style="width: 152px">
                    <input class="form-control input-sm" style="width:300px;" type="text" id="txtsupportno1" maxlength="10" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    onkeydown="fnNumericvalidation(this);" />
                </td>
                
            </tr>
            <tr>
            <td class="col-sm-2" align="right">
                    Account Manager Mobile Number
                </td>
                <td style="width: 152px">
                    <input class="form-control input-sm" style="width:300px;" type="text" id="txtaccountmob" maxlength="10" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    onkeydown="fnNumericvalidation(this);" />
                </td>
                <td  align="right" class="col-sm-2" style="width: 153px">
                   Support Number 2
                </td>
                <td style="width: 152px">
                    <input class="form-control input-sm" style="width:300px;" type="text" id="txtsupportno2" maxlength="10" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>
            <tr>
            <td align="right" class="col-sm-2" style="width: 153px">
                   Account Manager Email ID
                </td>
                <td>
                    <input type="text" id="txtcccountmsgemail"  class="form-control input-sm" style="width:300px;text-transform:lowercase;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
                <td align="right" class="col-sm-2" style="width: 153px">
                    Support Email ID
                </td>
                <td>
                    <input type="text" id="txtsupportemail"  class="form-control input-sm" style="width:300px;text-transform:lowercase;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
            </tr>

            <tr  id="trexpdate" >
                  <td align="right" class="col-sm-2" style="width: 153px">
                   Hosting Expiry Date
                </td>
                <td>
                    <input type="text" id="txtExpDate"  class="form-control input-sm" style="width:300px;text-transform:lowercase;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
                  <td align="right" class="col-sm-2" style="width: 153px">
                    Complaint Email ID
                </td>
                <td>
                    <input type="text" id="txtcomplaintemail"  class="form-control input-sm" style="width:300px;text-transform:lowercase;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>             
            </tr>

            <tr>
             <td align="right" class="col-sm-2" style="width: 153px">
                 ERP Version
                </td>
                <td>
                    <input type="text" id="txtvendor"  class="form-control input-sm" style="width:300px;text-transform:capitalize;" onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
                <td  align="right" class="col-sm-2" style="width: 153px">
                   Complaint Mobile Number 
                </td>
                <td style="width: 152px">
                    <input class="form-control input-sm" style="width:300px;" type="text" id="txtcomplaintmob" maxlength="10" onfocus="DoFocus(this);" onblur="DoBlur(this);" 
                    onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>

            <tr>
                <td class="col-sm-2" align="right" style="display:none">
                    Fax No
                </td>
                <td class="col-sm-2">
                    <input class="form-control input-sm" maxlength="12" type="text" style="width:168px;display:none" id="txtfaxno"  onfocus="DoFocus(this);" onblur="DoBlur(this);" />
                </td>
          
            </tr>
         
             


        

            <tr>
             
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input type="button" id="btnsubmit" class="btn btn-primary" value="Submit" onclick="fninsert()" />
                    <input type="button" id="btnclear" class="btn btn-danger" value="Refresh" onclick="window.location='../Master/OrganisationMaster.aspx'" />                     
                     <button type="button" class="btn btn-success glow-on-hover" data-toggle="modal" id="Arvind" data-target="#Myheart">Update Biometric Year</button> 
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" style="width: 100%; display: none;font-family:Book Antiqua">
            <tr>
                <td class="Label" align="center" style="width: 5%; color:Blue; font-weight:bold;">
                    Sr No
                </td> 
                <td class="Label" align="left" style="width: 15%; color:Blue; font-weight:bold;">
                   School Name
                </td>
                <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                   School Address
                </td>
                <td class="Label" align="left" style="width: 10%; color:Blue; font-weight:bold;">
                    Telephone No
                </td>
                <%--<td class="Label" style="width: 20%;">
                    Email ID
                </td>
                <td class="Label" style="width: 5%;">
                    School Registration No.
                </td>--%>
                <%--<td class="Label" style="width: 10%;">
                    Location
                </td>--%>
                <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                    Trust Name
                </td>
                <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                    Account Manager Name
                </td>
                <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                   Account Manager Contact Number
                </td>
               <td class="Label" align="left" style="width: 20%; color:Blue; font-weight:bold;">
                   Version
                </td>
                <td class="Label" align="center" style="width: 5%; color:Blue; font-weight:bold;">
                Update
                </td>
            </tr>
        </table>
    </div>
      <!-- Modal -->
    <div class="modal fade" id="Myheart" role="dialog">
        <div class="modal-dialog modal-sm">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"> Student/Staff RFID Year</h4>
                </div>
                <div class="modal-body">
                    <p>
                        Currect Acadmic_year</p>
                    <input type="text" class="form-control input-md" id="txtyear" disabled="disabled"/>
                    <div id="lblupdate" class="text-danger" style="font-weight: bold; text-transform: uppercase;">
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnRfidUpdate" class="btn btn-success" data-dismiss="modal" align="center">Update</button>
                </div>
            </div>
        </div>
    </div>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

            $('#Arvind').show();
            $('#autocompleteTable').show();
            var sona = $("#jaanu_my")[0].value;
            debugger;
            $('#txtyear')[0].value = sona;
            $("#btnRfidUpdate").click(function () {
                debugger;
                var sona = $('#txtyear')[0].value;
                if (sona != "") {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "OrganisationMaster.aspx/InsertupdateRfidYear",
                        data: "{Year:'" + sona + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "143") {
                                jAlert('Update Biometric Year Successfully', 'Information Message', function (r) {
                                    //window.location = "../Home/HomPg.aspx";
                                    //$('#btnRfidUpdate').prop('disabled', 'disabled');
                                    $('#Arvind').prop('disabled', 'disabled');                                    
                                });
                            }
                            else {
                                jAlert('Not Update Acadmic Year For Student RFID', 'Warning Message', function (r) {
                                    $("#Arvind").trigger("click");
                                });
                            }
                        },
                        error: function (msg) {
                            jAlert('Sorry,Technical Issue plz inform administrator.', 'Error Message', function (r) {
                            });
                        }
                    });
                }
                else {
                    jAlert('Acadmic Year cannot be blank', 'Warning Message', function (r) {
                        $("#Arvind").trigger("click");
                    });
                }
            });
        });



    </script>
    <style>

.glow-on-hover {
    width: 150px;
    height: 35px;
    border: none;
    outline: none;
    color: #fff;
    background: rgba(0, 177, 255, 0.77);
    cursor: pointer;
    position: relative;
    z-index: 0;
    border-radius: 10px;
}

.glow-on-hover:before {
    content: '';
    background: linear-gradient(45deg, #ff0000, #ff7300, #fffb00, #48ff00, #00ffd5, #002bff, #7a00ff, #ff00c8, #ff0000);
    position: absolute;
    top: -2px;
    left:-2px;
    background-size: 400%;
    z-index: -1;
    filter: blur(5px);
    width: calc(100% + 4px);
    height: calc(100% + 4px);
    animation: glowing 20s linear infinite;
    opacity: 0;
    transition: opacity .3s ease-in-out;
    border-radius: 10px;
}

.glow-on-hover:active {
    color: #000
}

.glow-on-hover:active:after {
    background: transparent;
}

.glow-on-hover:hover:before {
    opacity: 1;
}

.glow-on-hover:after {
    z-index: -1;
    content: '';
    position: absolute;
    width: 100%;
    height: 100%;
    background: rgba(0, 177, 255, 0.77);
    left: 0;
    top: 0;
    border-radius: 10px;
}

@keyframes glowing {
    0% { background-position: 0 0; }
    50% { background-position: 400% 0; }
    100% { background-position: 0 0; }
}
</style>
</asp:Content>
