<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TeacherSubjectMaster.aspx.cs" Inherits="Master_TaecherMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript" language="javascript">
    
        $(document).ready(function() 
        {
            $('#txtbatchcode').focus();
            $("#txtjoiningDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            
            var Controlarr=new Array("#btnsubmit","","");
            fnAccessApply(Controlarr);
           

var batches = ["Pre-Primary", "Primary", "Secondary"];

           $('#txtbatchcode').bind('keyup', function(e) {
               if ($('#txtbatchcode')[0].value.length > 1) {
                   if ($('#txtbatchcode')[0].value != "") {
                       $('#txtbatchcode').autocomplete({
                           source: batches,
                           select: function(event, ui) {
                               if (ui.item.value == "Pre-Primary") {
                                   $('#ddlclass').children('option').remove();
                                   fngetStandard("Pre-Primary");

                                   return false;
                               }
                               else if (ui.item.value == "Primary") {

                                   $('#ddlclass').children('option').remove();
                                   fngetStandard("Primary");

                                   return false;
                               }
                               else if (ui.item.value == "Secondary") {
                                   $('#ddlclass').children('option').remove();
                                   fngetStandard("Secondary");

                                   return false;

                               }

                           }
                       });
                   }
               }
           });
            
//            $('#ddlclass').bind("change", function() {
//                if ($(this).val() != "0") 
//                {
//                    fngetSubjectCode($('#txtcoursecode'));
//                }
//            });
                                                            
       });  
          
function fngetStandard(BatchCode) {


         $.ajax({
             type: "POST",
             url: "../MasterPage/Default.aspx/GetStandard",
             data: "{BatchCode:'" + BatchCode + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function(msg) {
                 if (msg.d.length > 0 || msg.d[0] != "") {
                     $('#ddlclass').children('option').remove();
                     $("#ddlclass").append('<option value="0">------Select------</option>');
                     for (var i = 0; i < msg.d.length; i++) {
                         if (BatchCode == "Pre-Primary") {
                             if (parseInt(msg.d[i]) == "1")
                                 $("#ddlclass").append("<option value=" + msg.d[i] + ">" + "Nursery" + "</option>");
                             if (parseInt(msg.d[i]) == "2")
                                 $("#ddlclass").append("<option value=" + msg.d[i] + ">" + "Jr. KG" + "</option>");
                             if (parseInt(msg.d[i]) == "3")
                                 $("#ddlclass").append("<option value=" + msg.d[i] + ">" + "Sr. KG" + "</option>");
                               
                         }
                         if (BatchCode == "Primary") {
                             $("#ddlclass").append("<option value=" + msg.d[i] + ">" + (parseInt(msg.d[i]) - 3) + "</option>");
                         
                         }
                         if (BatchCode == "Secondary") {
                             $("#ddlclass").append("<option value=" + msg.d[i] + ">" + (parseInt(msg.d[i]) - 3) + "</option>");
                            
                         }
                         

                     }
                 }
             },
             error: function(msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function(r) {

                 });
                 return;
             }
         });

     }
     
        function fngetSubjectCode(control) 
        {
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetSubjectCodewithbatchid",
                data: "{batchcode:'" + $('#txtbatchcode')[0].value + "',classname:'" + $('#ddlclass option:selected')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg)
                {
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) 
                        {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value=LTrim(RTrim(loc_array[1]));
//                            $('#txtbatchcode')[0].value = LTrim(RTrim(loc_array[1]));                            
                            return false;
                        }
                    });
                },
                error: function(msg) 
                {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r)
                    {
                        control.focus();
                    });
                    return;
                }
            });
        }           
        
        function fninsert()
         {
            if($('#txtdivision')[0].value=="")
            {
                jAlert('Please enter Division', 'Information Message', function(r) 
                {
                    $('#txtdivision').focus();
                });
                return;
            }
            if($('#txtteacher')[0].value=="")
            {
                jAlert('Please enter teacher name', 'Information Message', function(r)
                {
                    $('#txtteacher').focus();
                });
                return;
            }            
            if($('#ddlclass option:selected').val()=="0")
            {
                jAlert('Please select standard to admission.', 'Information Message', function(r)
                {
                    $('#ddlclass').focus();
                });
                return;
            }            
            
                if($('#txtcoursecode')[0].value=="")
                {
                    jAlert('Please enter course code', 'Information Message', function(r)
                    {
                        $('#txtcoursecode').focus();
                    });
                    return;
                }
                if($('#txtjoiningDate')[0].value=="")
                {
                    jAlert('Please enter date of joining', 'Information Message', function(r)
                    {
                        $('#txtjoiningDate').focus();
                    });
                    return;
                }
            var ListDetails = 
            [
               $('#txtbatchcode')[0].value,
               $('#txtteacher')[0].value,
               $('#ddlclass option:selected').val(),
               $('input[name=radiobutton]:checked').val(),
               $('#txtdivision')[0].value,
$('#txtcoursecode')[0].value==""?"0":$('#txtcoursecode')[0].value==null?"0":$('#txtcoursecode')[0].value=="null"?"0":$('#txtcoursecode')[0].value,
                $('#hiddenteacherid')[0].value,
                $('#txtjoiningDate')[0].value
            ]
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "TeacherSubjectMaster.aspx/InsertupdateTeacherDetails",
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
                                    jAlert('Record already exists.', 'Information Message', function(r) 
                                    {
                                        $('#btnsubmit').prop('disabled',null);                                       
                                    });
                                    break;
                                case "100":
                                    jAlert('Record inserted.', 'Information Message', function(r)
                                    {
                                                                               
                                    });
                                    break;
                                case "120":
                                    jAlert('Record not inserted.', 'Information Message', function(r)
                                    {
                                                                               
                                    });
                                    break;
                                case "50":
                                    jAlert('Record updated.', 'Information Message', function(r)
                                    {         
                                        fngetdataOnBatchCodeEnter();                              
                                    });
                                    break;
                                default:
                                    jAlert('Record not updated.', 'Information Message', function(r) 
                                    {                                       
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting teacher details', 'Error Message', function(r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
        }            
        
         function fnGetExistingDetails(ID) 
         {
            $.ajax({
                type: "POST",
                url: "TeacherSubjectMaster.aspx/GetExistingTeacherDetails",
                data: "{ID:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                        $('#hiddenteacherid')[0].value=ID;
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function(r) { $('#txtbatchno').focus(); });

                    }
                },
                error: function() {
                jAlert('Loading Error', 'Error Message', function(r) { $('#txtbatchno').focus(); }); 
                }
            });
        }
        
       function AssignvalueTextBoxes(item)
        {
            $('#txtbatchcode')[0].value=item.BatchCode;
               $('#txtteacher')[0].value=item.Name;
               
               $('#txtdivision')[0].value=item.Division;
               $('#txtcoursecode')[0].value=item.Destination;
               $('#txtjoiningDate')[0].value=item.BirthDate;
               
                if(item.BatchCode=="PRE-PRIMARY")
                            {
                               // $("#ddlclass").remove();
                               $('#ddlclass').children('option').remove();
                                $("#ddlclass").append('<option value="0">Select</option>');
                                $("#ddlclass").append('<option value="1">NURSERY</option>');
                                 $("#ddlclass").append('<option value="2">JR.KG</option>');
                                  $("#ddlclass").append('<option value="3">SR.KG</option>');
                                  
                            }
                            else if(item.BatchCode=="PRIMARY")
                            {
//                                $("#Pre-Primary").remove();
                               $('#ddlclass').children('option').remove();
                               $("#ddlclass").append('<option value="0">----Select----</option>');
                                $("#ddlclass").append('<option value="4">1</option>');
                                 $("#ddlclass").append('<option value="5">2</option>');
                                  $("#ddlclass").append('<option value="6">3</option>');
                                   $("#ddlclass").append('<option value="7">4</option>');
                                 $("#ddlclass").append('<option value="8">5</option>');
                                  $("#ddlclass").append('<option value="9">6</option>');
                                   $("#ddlclass").append('<option value="10">7</option>');
                                  
                            }
                            else if(item.BatchCode=="SECONDARY")
                            {
                            $('#ddlclass').children('option').remove();
//                                $("#ddlclass").remove();
                                $("#ddlclass").append('<option value="0">----Select----</option>');
                                $("#ddlclass").append('<option value="11">8</option>');
                                 $("#ddlclass").append('<option value="12">9</option>');
                                  $("#ddlclass").append('<option value="13">10</option>');
                                    
                                 
                            }
                            $('#ddlclass')[0].value=item.Year;
        }
        
        function fngetdataOnBatchCodeEnter() 
        {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            
            $.ajax({
                type: "POST",
                url: "TeacherSubjectMaster.aspx/GetExistingTeacherDetailsOnEnter",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable',msg);                            
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
//                                    
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                        
                }
            });
        }           
        
        //on batchcode enter
        function fngetTeacher() 
        {     
            var loc_array =$('#txtbatchcode')[0].value.split('|');
            $('#txtbatchcode')[0].value = loc_array[0];
            if(loc_array.length > 1)
                $('#hiddenBatchId')[0].value= loc_array[7];                 
           $.ajax({
                type: "POST",
                url: "TeacherSubjectMaster.aspx/GetTeacherDetails",
                data: "{BatchCode:" + $('#txtbatchcode')[0].value + ",Classname:'"+$('#ddlclass option:selected').val()+"',Division:'"+$('#txtdivision')[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg != "null" && msg != null)
                    {
                        if (msg.d != "null" && msg.d != null) 
                        {
                            if (msg.d.length > 0)
                            {    
                                deleteRow('autocompleteTable'); 
                                $('#autocompleteTable').show(); 
                                addTableRow('#autocompleteTable',msg);  
                            } 
                            else 
                            {
                                jAlert('Record not found.', 'Information Message', function(r)
                                {                                   
                                });
                            }
                         }
                    }
                },  
                error: function(msg) 
                {                    
                    $('#btnsubmit').prop('disabled', null);
                }
            });
        }           
        //add /del col in table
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
                 
                    for (var i = 0; i < n; i++) 
                    {
                        switch (i)
                        {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].BatchCode;   
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].Year;
                                tds += "</td>";
                                break;                                
                                case 4:
                                tds += "<td style='width:5%;'>";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break; 
                             case 5:
                                tds += "<td style='width:5%;'>";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;    
                             case 6:
                                var Access = '<%= Session["Access"] %>';
                                tds += "<td style='width:5%;'align='center' >";
                                if($('input[name=radiobutton]:checked').val()=="2"){
                                    if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                                        tds += "<a href='#' onclick='fnGetExistingDetails("+msg.d[z].ID+")' class='table-edit'></a>"
                                }
                                else{
                                    if(Access.toLowerCase()=="f")
                                        tds += "<a href='#' onclick='PromptAlert("+msg.d[z].BatchID+","+msg.d[z].BatchID+")' class='table-delete'></a>"
                                }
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
//        function OnUpdate(ID)
//        {
//           $.ajax({
//                type: "POST",
//                url: "TeacherSubjectMaster.aspx/GetExistingTeacherDetails",
//                data: "{TeacherId:"+ID+"}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function(msg) 
//                {
//                    if (msg.d.length > 0)
//                    {
//                         $('#hiddenteacherid')[0].value=ID;
//                         $('#txtteacher')[0].value=msg.d[0].Name;  
//                         $('#ddlclass').val(msg.d[0].strClass);  
//                         $('#txtdivision')[0].value=msg.d[0].Division; 
//                         if($('input[name=degreejunior]:checked').val()=="4")
//                            $('#txtcoursecode')[0].value=msg.d[0].Subject; 
//                         else 
//                            $('#txtcoursecode')[0].value="";  
//                    } 
//                    else 
//                    {
//                        jAlert('Record not found', 'Information Message', function(r) {  });
//                    }
//                },
//                error: function() 
//                {
//                    jAlert('Loading Error', 'Error Message', function(r) { }); 
//                }
//            });       
//      
//        }  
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
            catch (e) 
            {
                alert(e);
            }
        }
        function OnRadioClick(radio)
        {         
            deleteRow('autocompleteTable'); 
            $('#autocompleteTable').hide(); 
            $('#txtdivision')[0].value="";
            $('#txtcoursecode')[0].value=""; 
            $('#txtteacher')[0].value=""; 
            $('#txtbatchfor')[0].innerHTML="";
            $('#txtteacher')[0].value="";  
            $('#txtbatchcode')[0].value="";           
            $('#btnsubmit').prop('disabled',null);           
           
           var Access = '<%= Session["Access"] %>';
            if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
            $('#btnsubmit').prop('disabled',null);   
            $('#ddlclass').get(0).options.length=0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0"); 
            
            if (radio.value == "2") 
            {
                    $('#rbtexisting').attr('checked','checked');
                    $('#rbtnew').prop('checked',null);
                    fngetdataOnBatchCodeEnter();
                    $('#btnsubmit')[0].value="Update";
                }
                else{
                    $('#btnsubmit')[0].value="Submit";
                    $('#rbtnew').attr('checked','checked');
                    $('#rbtexisting').prop('checked',null);
                }
            
            $('#txtbatchcode').focus();                    
        }     
        function OnChangecheckbox(checkbox)
        {                         
            $('#txtcoursecode')[0].value="";
            $('#txtdivision')[0].value="";    
            deleteRow('autocompleteTable'); 
            $('#autocompleteTable').hide();   
            $('#txtteacher')[0].value="";
             $('#trsecondaryexam').show();     
//            if(checkbox.value == "3")
//            {                
//                $('#rbtprimary').attr('checked', 'checked');
//                $('#rbtsecondary').prop('checked', null);
//                $('#rbtjunior').prop('checked', null);
//                $('#rbtsenior').prop('checked', null);
//                $('#trsecondaryexam').hide();
//                fngetBatchCodewithclass($('#txtbatchcode'),"3,4,5,6");            
//            }           
//            else if(checkbox.value == "4")
//            {
//                $('#rbtsecondary').attr('checked', 'checked');
//                $('#rbtprimary').prop('checked', null);
//                $('#rbtjunior').prop('checked', null);
//                $('#rbtsenior').prop('checked', null);
//                $('#trsecondaryexam').show();
//                fngetBatchCodewithclass($('#txtbatchcode'),"7,8,9,10,11,12");
//            }
//            else if(checkbox.value == "5")
//            {                
//                $('#rbtprimary').attr('checked',null);
//                $('#rbtsenior').prop('checked', null);
//                $('#rbtsecondary').prop('checked', null);
//                $('#rbtjunior').prop('checked','checked');
//                $('#trsecondaryexam').hide();
//                fngetBatchCodewithclass($('#txtbatchcode'),"1");
//            }
//            else if(checkbox.value == "6")
//            {                
//                $('#rbtsenior').attr('checked', 'checked');
//                $('#rbtsecondary').prop('checked', null);
//                $('#rbtprimary').prop('checked', null);
//                $('#rbtjunior').prop('checked', null);
//                $('#trsecondaryexam').hide();
//                fngetBatchCodewithclass($('#txtbatchcode'),"2");  
//            }                  
        }    
//        function fnGetClass()
//        {                
//            $.ajax
//            ({
//                type: "POST",
//                url: "../MasterPage/Default.aspx/GetClasswithBatchCode",
//                data: "{BatchCode:'" +$('#txtbatchcode')[0].value + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function(msg) 
//                {
//                    if (msg.d.length > 0) 
//                    {
//                        $('#ddlclass').get(0).options.length=0
//                        $('#ddlclass').get(0).options[0] = new Option("Select", "0");
//                        $('#hiddenBatchId')[0].value=msg.d[0].BatchID;
//                        $.each(msg.d, function(index, item)
//                        {
//                            $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
//                        }); 
//                        $('#ddlclass').bind("change",function()
//                        {     
//                            if($('input[name=radiobutton]:checked')[0].value==2)
//                            {                         
//                                  if($('#ddlclass option:selected')[0].innerText=="Select")
//                                  {
//                                      jAlert('Please select standard', 'Error Message', function(r)
//                                      {
//                                            $('#ddlclass').focus();
//                                      });
//                                  }
//                                  else
//                                        fngetTeacher();  
//                            }
//                        });
//                         
//                    }
//                    else 
//                    {
//                        jAlert('Please select standard', 'Information Message', function(r)
//                        {
//                            $('#ddlclass').focus();
//                        });
//                    }
//                },
//                error: function(msg) 
//                {
//                    jAlert('Loading Error' + msg.d, 'Error Message', function(r) {
//                        $('#ddlclass').focus();
//                    });
//                    return;
//                }
//            });
//        }    
//        
        function OnDelete(ID)
        {
                jConfirm('Are you sure, you want to delete this record ?', 'Prompt for deletion', function(r){
                if(r)
                {
                    fndeletebatch(ID);
                }
            });  
        }
        
        function fndeletebatch(ID)
        {
           $.ajax
           ({
                type:"POST",
                url:"TeacherSubjectMaster.aspx/Deletebatch",
                data: "{TeacherId:"+ID+"}",
                //data:"{Name:"+name+"}",
                contentType:"application/json; charset=utf-8",
                dataType:"json",
                success:function(msg)
                {
                    switch(msg.d)
                    {
                        case "100":
                            jAlert('Record deleted successfully', 'Record Deleted', function(r) 
                            {
                            });
                        break;
                        case "50":
                            jAlert('Record not Deleted.', 'Record not Deleted', function(r) {$('#txtbatchcode').focus()});
                            break;
                        case "0":
                        case "-1":
                            jAlert('Record not Deleted.', 'Record not Deleted', function(r) {}); 
                        break;
                    }
                },
                error: function(msg){
                     jAlert('Error occured while deleting record.'+msg, 'Error occured', function(r) {}); 
                }
            });
      }                            
    </script>

    <input type="hidden" id="hiddenteacherid" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchId" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Master >> Teacher Subject Master</span>
    <div class="header">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table id="table1" style="width: 100%;">
            <%--<tr>
                <td align="justify" colspan="4" valign="middle" style="padding-left: 300px;">
            <input name="degreejunior" type="checkbox" id="rbtjunior"  checked="checked" value="5" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;JUNIOR&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input name="degreejunior" type="checkbox" id="rbtsenior"  value="6" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;SENIOR&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <input name="degreejunior" type="checkbox" id="rbtpreprimary"  checked="checked" value="1" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;PRE-PRIMARY SECTION&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input name="degreejunior" type="checkbox" id="rbtprimary" value="2" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;PRIMARY SECTION(1 TO 4)&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input name="degreejunior" type="checkbox" id="rbtprimary2" value="3" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;PRIMARY SECTION II(5 TO 4)&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <input type="checkbox" name="degreejunior" id="rbtsecondary" value="4" onclick="OnChangecheckbox(this);" />
                        &nbsp;&nbsp;SECONDARY
                </td>
            </tr>--%>
            <tr>
                <td class="Label" align="right">
                    Batch Code&nbsp;&nbsp;
                </td>
                <td class="Label" style="width: 130px;">
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" id="txtbatchfor" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 10%;">
                    <select id="ddlclass" style="width: 130px;">
                        <option>Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <input id="txtdivision" onfocus="DoFocus(this);" class="inputText" maxlength="1"
                        onkeydown="fnAlphavalidation(this);" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Name of Teacher&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtteacher" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Joining Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtjoiningDate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr id="trsecondaryexam">
                <td class="Label" align="right" style="width: 40%;">
                    Subject&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcoursecode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
            </tr>
            <tr>
                <td align="center" colspan="4">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr align="center">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 20%;">
                    Name
                </td>
                <td style="width: 10%;">
                    Batch Code
                </td>
                <td style="width: 5%;">
                    Class
                </td>
                <td style="width: 2%;">
                    Division
                </td>
                <td style="width: 5%;">
                    Subject
                </td>
                <td style="width: 5%;">
                    Update
                </td>
                <%--<td style="width: 5%;">                   
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>
</asp:Content>
