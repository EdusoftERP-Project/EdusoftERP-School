<%--<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DancefeeMaster.aspx.cs" Inherits="Master_DancefeeMaster"  %>--%>

<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DancefeeMaster.aspx.cs" Inherits="Master_DancefeeMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

    <script type="text/javascript" language="javascript">
       
       $(document).ready(function()
       {
       $('#txtdancetype').focus();
       $('#txtdancecode')[0].value = "00";
       $('#trcode').hide();
       $('#txtdancecode').attr('disabled','disbaled');
       
               
               $('#txtdancetype').bind('keyup', function(e)
            {
                if($('#txtdancetype')[0].value!="")
                {
                if($('input[name=radiobutton]:checked').val()=="2")
                {
                   if($('#txtdancetype')[0].value.length >=1)
                   {
                        fngetExistingDetails($('#txtdancetype'));
                   }    
                }
                }
                
                  var Controlarr=new Array("#btnsubmit","","","","");
                  fnAccessApply(Controlarr);
          
             
            $('#txtdancefee').attr('alt', 'integer').setMask();
            $('#txtdancecode').attr('alt', 'integer').setMask();
             });
             $('#txtdancetype').focus();
             });
             function OnRadioClick(ratio) {
                 $('#hiddenBatchID')[0].value = "";
                 $('#txtdancetype').focus();
                 $('#txtdancefee')[0].value = "0";
                 $('#txtduration')[0].value = "1";
                 var Access = '<%= Session["Access"] %>';
                 if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                     $('#btnsubmit').prop('disabled', null);
                 deleteRow('autocompleteTable');
                 $('#txtduration')[0].value = "1";
                 $('#table1 input:text').each(function (index) {
                     var textbox = $(this)[0];
                     if (textbox.alt == "")
                         textbox.value = "";
                     else
                         textbox.value = "00";
                 });

                 if (ratio.value == "2") {
                     $('#rbtexisting').attr('checked', 'checked');
                     $('#rbtnew').prop('checked', null);
                     $('#table1').hide();
                     $('#trcode').hide();
                     $('#btnsubmit')[0].value = "Update";
                     $('#txtduration')[0].value = "1";
                     $('#autocompleteTable').show();
                     fnGetExistingDetails("0");
                     //                fngetDancefeeMaster("0");
                 }
                 else {
                     $('#btnsubmit')[0].value = "Submit";
                     $('#rbtnew').prop('checked', 'checked');
                     $('#rbtexisting').prop('checked', null);
                     $('#table1').show();
                     $('#txtduration')[0].value = "1";
                     $('#txtdancefee')[0].value = "0";
                     $('#trcode').hide();
                     $('#txtdancecode')[0].value = '00';
                     $('#txtdancecode').attr('readonly', 'readonly');
                     $('#autocompleteTable').hide();
                     $('#txtdancetype').focus();
                 }
             }
                    
        function fninsert()
        {
                  calculation("");
             if($('#txtdancetype')[0].value=="")
            {
                jAlert("Please Enter Day Boarding Type", "Alert", function (r) {
                $('#txtdancetype').focus();
                });
                return;
            }
            if($('#txtminstudent')[0].value=="")
            {
                jAlert("Please Enter Minimum Student","Alert", function(r){
                $('#txtminstudent').focus();
                });
                return;
            }
            if($('#txtmaxstudent')[0].value=="")
            {
                jAlert("Please Enter Maximum Student","Alert", function(r){
                $('#txtmaxstudent').focus();
                });
                return;
            }
            if($('#txtdancefee')[0].value == "" || parseFloat($('#txtdancefee')[0].value) == "0.00")
            {
                jAlert("Please Enter Day Boarding Fee", "Alert", function (r) {
                $('#txtdancefee').focus();
                });
                return;
            }
            if($('#txtduration')[0].value=="")
            {
                jAlert("Please Enter the Duration","Alert", function(r){
                $('#txtduration').focus();
                });
                return;
            }
            $('#btnsubmit').prop('disabled','disabled');
            var ListDetails=[
           $('#txtdancetype')[0].value,
            $('#txtminstudent')[0].value,
            $('#txtmaxstudent')[0].value,
            $('#txtdancefee')[0].value,
            $('input[name=radiobutton]:checked').val(),
            $('#hiddenCode')[0].value,
            $('#txtduration')[0].value];
            
            var jsonText=JSON.stringify({ilist:ListDetails});
            
            $.ajax(
            {
                type:"POST",
                data:jsonText,
                url:"DancefeeMaster.aspx/InsertupdateDancedetails",
                contentType: "application/json; charset=utf-8",
                datatype:"json",
                success:function(msg)
                {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) 
                            {
                                if (msg.d == "333")
                                {
                                    jAlert('Day Boarding details already existed.', 'Alert', function (r) {
                                        //$('#hiddenBatchID')[0].value="";
                                        $('#btnsubmit').prop('disabled',null);
                                        $('#txtfeetype').focus();
                                    });
                                }
                                if (msg.d == "150") 
                                {
                                    jAlert('&nbsp;&nbsp;&nbsp;Day Boarding details cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Student have paid fee.', 'Alert', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtdancetype').focus();
                                    });
                                }
                                else {
                                 switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Day Boarding details Inserted', 'Alert', function (r) {
//                                                $('#txtdancecode')[0].value = msg.d;
//                                                OnRadioClick("1");
//                                                $('#btnsubmit').prop('disabled', null);
                                            });
                                            break;
                                        case "2":
                                            jAlert('Day Boarding details updated.', 'Alert', function (r) {
                                                $('#txtdancetype').focus();
                                            });
                                            break;
                                        default:
                                            jAlert('Day Boarding details  not updated.', 'Alert', function (r) {
                                                $('#txtdancetype').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                             else {
                                 jAlert('Error occured while Inserting Day Boarding Details', 'Error Message', function (r) {
                                    $('#txtdancecode').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Day Boarding Details', 'Error Message', function (r) {
                                $('#txtdancecode').focus();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                 error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                        //ClearForm();
                    });
                    return;
                }
            });            
        }     
                   
          function fngetDancefeeMaster()
          {
          $.ajax({
          type:"post",
          url:"DancefeeMaster.aspx/GetDancefeeMaster",
          data:"{DanceType:'"+$('#txtdancetype')[0].value+"'}",
          contentType:"application/json; charset=utf-8",
          dataType:"json",
          success:function(msg)
          {
              $('#txtdancetype').autocomplete
              ({
                  source:msg.d,
                  select:function(event,ui)
                  {
                      var loc_array=ui.item.value.split(' | ');
                      $('#txtdancecode')[0].value=LTrim(RTrim(loc_array[0]));
                      
//                      $('#hiddenCode')[0].value=LTrim(RTrim(loc_array[0]));
                      $('#txtdancetype')[0].value=LTrim(RTrim(loc_array[1]));      
                      $('#txtminstudent')[0].value=LTrim(RTrim(loc_array[2]));
                      $('#txtmaxstudent')[0].value=LTrim(RTrim(loc_array[3]));
                      $('#txtdancefee')[0].value=LTrim(RTrim(loc_array[4]));
                      return false;
                  }
              });
          },
          error:function(msg)
          {
               jAlert('Error Description:' + msg.d, 'Error Message', function(r) 
                        {
                        });
                        return;
          }
          });
          }
                 
              function Update(DanceType) 
              {
            $.ajax({
                type: "POST",
                url: "DancefeeMaster.aspx/GetExistingDancefeeDetails",
                data: "{DanceType:'" + DanceType + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#autocompleteTable').hide();
//                        fnGetExistingDetails(DanceType);
                        AssignvalueTextBoxes(msg.d[0]);
                        
                    }
                    else
                        jAlert('Record not found', 'Alert', function(r) {
                            $('#txtdancetype').focus();
                        });
                },
                error: function() {
                    jAlert('Loading Error', 'Error Message', function(r) { $('#txtdancetype').focus(); });
                }
            });
        }
                 
                  function fndelAcd(DanceType)
                  {
                            PromptAlert(DanceType);
                  }
                 
         function fnGetExistingDetails(DanceType) 
        {
            $.ajax({
                type: "POST",
                url: "DancefeeMaster.aspx/GetExistingDancefeeDetails",
                data: "{DanceType:'" + DanceType + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)  {
               
                    if (msg.d.length > 0) 
                    {
                        if(DanceType=="0")
                        {
                           deleteRow('autocompleteTable');
                           $('#autocompleteTable').show();   
                           addTableRow('#autocompleteTable',msg); 
                           $('#autocompleteTable').show();
                           
                        }
                        else
                        {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }    
                    } 
                    else 
                    {
                        jAlert('Record not found', 'Alert', function(r) { $('#txtdancetype').focus(); });
                    }
                },
                error: function() 
                {
                    jAlert('Loading Error', 'Error Message', function(r) { }); 
                }
            });
           
        }
          
          function PromptAlert(DanceType)
        {
            jConfirm('Are u sure, wants to delete this details', 'Prompt for deletion', function(r)
            {
                if(r)
                {
                     fndeletedancetype(DanceType);
                }
            });  
        }
          
       function fndeletedancetype(DanceType)
       {
           $.ajax(
               {
                    type:"POST",
                    url:"DancefeeMaster.aspx/DeleteDance",
                    data:"{DanceType:'"+DanceType+"'}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                        if(DanceType=="0")
                        {
                            jAlert('Day Boarding Type details not deleted', 'Alert', function (r) 
                            { 
                                $('#txtDanceType').focus(); 
                                 fnGetExistingDetails("0");
                            });
                         }   
                        else
                        {
                            jAlert('Day Boarding Type details deleted', 'Alert', function (r) 
                            { 
                                fnGetExistingDetails("0");
//                                fnGetExistingDetails("0");
                            });                              
                        }    
                    } 
                    else 
                    {
                        jAlert('Record not found', 'Alert', function(r) 
                        { 
                             $('#txtDanceType').focus(); 
                        });
                    }
                },
                error: function() 
                {
                    jAlert('Loading Error', 'Error Message', function(r) { }); 
                }
            });
        } 
        
         function addTableRow(jQtable, msg)
        {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

         for(var z=0;z< msg.d.length;z++)
         {   
            var count = table.rows.length;
            jQtable.each(function() 
            {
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
//                            case 1:
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += msg.d[z].DanceCode;
//                                tds += "</td>";
//                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].DanceType;                                        
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].MinimumStudent;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].April;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].DanceFee+".00";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].Duration;
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:5%;' align='center'>";
                                var Access = '<%= Session["Access"] %>';
                                if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                                    tds += "<a href='#'  onclick='Update(" + msg.d[z].DanceCode + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"                                    
                                    var User = '<%=Session["UserName"]%>';
                                    if (User !== "Admin") {
                                        debugger;
                                        $('#moti').hide();
                                    }
                                    else {
                                        tds += "<a href='#' id=moti onclick='PromptAlert(" + msg.d[z].DanceCode + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></a>"
                                        tds += "</td>";
                                    }                                   
                                break;  
                        
//                               case 7:
//                                    tds += "<td style='width:10%;' align='center'>";
//                                    var username = '<%= Session["UserName"] %>';
//                                    var Access = '<%= Session["Access"] %>';
//                                    if((Access.toLowerCase()=="f" || Access.toLowerCase()=="m") && username.toLowerCase()=="admin")
//                                          tds += "<a href='#' onclick='fndelAcd("+ msg.d[z].DanceCode+")' class='table-delete'></a>"
//                                    else
//                                          tds += "<a href='#' class='table-delete'></a>"
//                                    tds += "</td>";
//                                    break;   
                        }
                    }
                tds += '</tr>';
              
                if ($('tbody', this).length > 0) 
                {
                    $('tbody', this).append(tds);
                }
                else 
                {
                    $(this).append(tds);
                }
            });
          }
        }
        
           function deleteRow(tableID) 
        {
            try 
            {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                for (var i = 1; i < rowCount; i++)
                {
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
           function AssignvalueTextBoxes(item)
          {
         
          $('#txtdancecode')[0].value=item.DanceCode; //0
          $('#txtdancetype')[0].value=item.DanceType;
          $('#txtminstudent')[0].value=item.MinimumStudent;
          $('#txtmaxstudent')[0].value=item.April;
          $('#txtdancefee')[0].value=item.DanceFee;//5
          $('#txtduration')[0].value=item.Duration;
          $('#hiddenCode')[0].value=item.DanceCode;
          calculation($('#txtduration')[0].value)
          $('#txtdancetype').focus();
           $('#table1').show();
          }
          function calculation(amt)
          {
            $('#txttotal')[0].value=parseFloat($('#txtdancefee')[0].value) * parseInt($('#txtduration')[0].value);
          }
          
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Masters  >>Fees Detail Master</span>
    <div class="header" style="color:FloralWhite;font-family:Book Antiqua; padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table width="100%" id="table1" class=" data-table " style="font-family:Book Antiqua">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr id="trcode">
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Code&nbsp;
                </td>
                <td style="width:210px;">
                    <input id="txtdancecode" class="form-control input-sm" style="width:200px;" readonly="readonly" value="000" />
                </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Day Boarding Type
                </td>
                <td style="width:210px;">
                    <input id="txtdancetype" class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);"  style="text-align:left;width:200px;"/>
                </td>
                <td style="width:10%;"  align="right">
                    Min Student
                </td>
                <td>
                    <input id="txtminstudent" class="form-control input-sm"  maxlength="3" onkeydown="return Numericvalidation();"  style="text-align:right;width:200px;"/>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Max Student
                </td>
                <td style="width:210px;">
                    <input id="txtmaxstudent" class="form-control input-sm" style="width:200px;"
                        onkeydown="return Numericvalidation();" maxlength="3" style="text-align:right;width:133px;"/>
                </td>
                <td class="col-sm-2" align="right" >
                     Day Boarding Fee Monthly
                </td>
                <td>
                    <input id="txtdancefee" class="form-control input-sm" value="0" onkeydown="return Numericvalidation();" onblur="calculation(this);"   maxlength="6" style="text-align:right;width:200px;"/>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    For Duration(In Month)
                </td>
                <td style="width:210px;">
                    <input id="txtduration"  class="form-control input-sm"  onblur="calculation(this);" onkeydown="return Numericvalidation();"  style="text-align:right;width:200px;"/>
                </td>
                <td class="col-sm-2" align="right">
                    Total
                </td>
                <td>
                    <input id="txttotal"   class="form-control input-sm"
                        onkeydown="return Numericvalidation();" maxlength="2" disabled="disabled"  style="text-align:right;width:200px;"/>
                </td>
                
            </tr>
           <%-- <tr>
            <td class="col-sm-2" align="right" style="width: 35%;">Total
            </td>
            <td>
                <input id="txttotal" class="form-control input-sm"  disabled="disabled"  style="text-align:right;width:220px;"/>            
            </td>
            </tr>--%>
            <tr>
                <td colspan="4" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <%--<input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location='../Master/DancefeeMaster.aspx'" />
               <input class="btn " id="Button1" value="Exit" type="button"style="background-color:#d9534f;border-color:#d43f3a" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" align="center" class="table table-condensed table-bordered data-table" style="width:100%;display: none;font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%;" align="center">
                    Sr No
                </td>
                <td style="width: 25%;" align="center">
                    Day Boarding Type
                </td>
                <td style="width: 10%;" align="center">
                    Minimum Student
                </td>
                <td style="width: 10%;" align="center">
                    Maximum Student
                </td>
                <td align="center" style="width: 10%;">
                    Day Boarding Fee Monthly
                </td>
                <td align="center" style="width: 5%;">
                    Duration <br/>(In Month)
                </td>
                <td style="width: 11%;" align="center">
                    Update
                </td>
                <%--<td style="width: 5%;">
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
