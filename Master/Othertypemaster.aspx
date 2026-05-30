<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="Othertypemaster.aspx.cs" Inherits="Master_Othertypemaster" 
 %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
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
    <script type="text/javascript" language="javascript">
        $(document).ready(function() {

            $('#txtfeetype').focus();           
           //change disabeled if full rigths user not login.
           var Controlarr=new Array("#btnsubmit","#rbtexisting","#rbtdeletion","","");
            fnAccessApply(Controlarr);
            //New adding
            $('#rbtexisting').attr('checked', 'checked');            
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit')[0].value = "Update";
            deleteRow('autocompleteTable');
            $('#table1').hide();
            fngetdataOnBatchCodeEnter();
            //end adding
        });
 
        function OnRadioClick(ratio)
         {
            if (ratio.value == "3") {
                 deleteRow('autocompleteTable');
              fngetdataOnBatchCodeEnter();
            }
            else{
                
               // $('#table1').show();
            
                $('#autocompleteTable').hide();
                
               
                $('#hiddenID')[0].value="";
                
                $('#table1 input:text').each(function(index) {
                    var textbox = $(this)[0];
                    if (textbox.alt == "")
                        textbox.value = "";
                    else
                        textbox.value = "000";
                });
                 var Access = '<%= Session["Access"] %>';
                 if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                    $('#btnsubmit').prop('disabled',null);
                
                if (ratio.value == "2") {
                    $('#rbtexisting').attr('checked','checked');
                    $('#rbtnew').prop('checked',null);
                    
                    $('#btnsubmit')[0].value="Update";
                   deleteRow('autocompleteTable');
                   fngetdataOnBatchCodeEnter();
                }
                else{
                    $('#btnsubmit')[0].value="Submit";
                    $('#rbtnew').attr('checked','checked');
                    $('#rbtexisting').prop('checked', null);
                    $('#table1').show();
                    $('#autocompleteTable').hide();
                }
                $('#txtfeetype').focus();
              }  
        }
        function GetMenusDetails() 
	    {   
	        var arr=[];
		    $.ajax({
			    type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 41 + '"}',
			    success: function(msg)
			    {
				    if(msg.d.length > 0)
				    {
    				    var id="", pre=0, pri=0;
				  	    for(var i=0; i < msg.d.length; i++)
				        {
				            var ad=[msg.d[i].MenuID];
			                arr.push(ad);
			                if(parseInt(ad) == "41")
			                    pre=1;
			                if(parseInt(ad) == "42" )
                                pri = 1 ;
				        }
				        if(parseInt(msg.d.length) > "1" && parseInt(pre) == "1")
				        {
				            for(var k = 41;k < 43; k++)
                            {
                                  var b=true;
                                  for (var p= 0; p < arr.length; p++)
                                  {
                                      if(k==arr[p])
                                      {
                                           b=false;
                                           var id="#g"+k;
                                           $(id).show();
                                      }
                                  }
                                  if(b)
                                  {
                                     var id="#g"+k;
                                     $(id).hide();
                                  }
                             }
                        }
                        var data=document.location.pathname.match(/[^\/]+$/)[0];
                        if(data=="Othertypemaster.aspx" && parseInt(pre) == "1")
                            return false;
				        if(parseInt(pre) == "1")
				            window.parent.location = "../Master/Othertypemaster.aspx";
				        else if(parseInt(pre) != "1" && parseInt(pri) == "1")
				            window.parent.location = "../Master/otherfeemaster.aspx";
				    }
				    else
				    {
				        for(var k = 41;k < 43; k++)
                        {
                            var id="#g"+k;
                            $(id).show();
                        }
                    }
			    },
			    error: function()
			    {
				    jAlert('Error occured.','Error Message',function(r)
				    {
				    });
			    }
		    });
	    }
        function fninsertBatch() 
        {
            if($('#txtfeetype')[0].value==""){
                jAlert('Please Enter Other Type Details', 'Information Message', function(r) {
                    $('#txtfeetype').focus();
                });
                return;
            }
           
                                                                           
            var ListDetails = [
             
               $('#txtfeetype')[0].value,
             
               $('input[name=radiobutton]:checked').val(),
               $('#hiddenID')[0].value
               ];
            $('#btnsubmit').prop('disabled','disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Othertypemaster.aspx/InsertupdateOtherFeeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "333":
                                    jAlert('Other type details already existed.', 'Information Message', function(r) {
                                        //$('#hiddenBatchID')[0].value="";
                                        $('#btnsubmit').prop('disabled',null);
                                        $('#txtfeetype').focus();
                                    });
                                    break;
                                case "150":
                                    jAlert('&nbsp;Other type details cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fee assign to this type.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled',null);
                                        $('#txtfeetype').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Other Type details Inserted.', 'Information Message', function(r) {
                                        $('#txtfeetype').focus();
                                        window.location.reload();
                                    });
                                    break;
                                case "50":
                                    jAlert('Other Type details Updated.', 'Information Message', function(r) {
                                        $('#txtfeetype').focus();
                                        fngetdataOnBatchCodeEnter();
                                    });
                                    break;
                                default:
                                    jAlert('Other Type details not Updated.', 'Information Message', function(r) {
                                        $('#txtfeetype').focus();
                                        window.location.reload();
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Other Type details', 'Error Message', function(r) {
                                $('#txtfeetype').focus();
                                window.location.reload();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function(r) {
                            $('#txtfeetype').focus();
                            window.location.reload();
                        });
                        return;
                    }
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        window.location.reload();
                    });
                    return;
                    return;
                }
            });
        }
        
        function fnGetExistingotherDetails(ID) 
        {
            $.ajax({
                type: "POST",
                url: "Othertypemaster.aspx/GetExistingotherpefeetyDetails",
                data: "{ID:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) 
                {
                    if (msg.d.length > 0) 
                    {
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    } 
                    else 
                    {
                        jAlert('Record not found', 'Information Message', function(r) { $('#txtfeetype').focus(); });

                    }
                },
                error: function() 
                {
                jAlert('Loading Error', 'Error Message', function(r) { $('#txtfeetype').focus(); }); 
                }
            });
        }

        function AssignvalueTextBoxes(item) {
               $('#hiddenID')[0].value=item.ID;
               $('#txtfeetype')[0].value=item.Remarks;
               $('#txtfeetype').focus();
        }
        
        //on batchcode enter
        function fngetdatafordelete() 
        {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            
           
            $.ajax({
                type: "POST",
                url: "Othertypemaster.aspx/GetExistingotherDetails",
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
                                    $(control).focus();
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $(control).focus();    
                }
            });
        }   
        
        
        //on batchcode enter
        function fngetdataOnBatchCodeEnter() 
        {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            
           
            $.ajax({
                type: "POST",
                url: "Othertypemaster.aspx/GetExistingOtherDetailsOnEnter",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#table1').hide();
                                $('#autocompleteTable').show();
                            } else {
                                jAlert('Record not found.', 'Information Message', function(r) {
                                    
                                });
                            }
                         }
                    }
                },
                error: function(msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $(control).focus();    
                }
            });
        }               
        //add /del col in table
        function addTableRow(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                               
                            case 2:
                                var Access = '<%= Session["Access"] %>';
                                tds += "<td style='width:5%;'align='center' >";
                                if($('input[name=radiobutton]:checked').val()=="2"){
                                    if(Access.toLowerCase()=="f" || Access.toLowerCase()=="m")
                                        tds += "<a href='#' onclick='fnGetExistingotherDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
                                else{
                                    if(Access.toLowerCase()=="f")
                                        tds += "<a href='#' onclick='PromptAlert("+msg.d[z].ID+")' class='table-delete'></a>"
                                }
                                tds += "</td>";

                                break;
                            case 3:
                                var GroupID = '<%= Session["GroupID"] %>';
                                tds += "<td style='width:3%;'align='left' >";
                                if ($('input[name=radiobutton]:checked').val() == "2" && GroupID.toString() == "1") {
                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></span></a>"
                                }
                                else {
                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"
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
         
        function PromptAlert(ID){
            jConfirm('Are you sure, you want to delete this other type', 'Prompt for deletion', function(r){
                if(r){
                    fndeletebatch(ID);
                }
            });  
        }
       function fndeletebatch(ID){
           $.ajax(
               {
                    type:"POST",
                    url:"Othertypemaster.aspx/Deletebatch",
                    data:"{ID:'"+ID+"'}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        switch(msg.d)
                        {
                            case "100":
                                jAlert('Other type deleted successfully', 'Record Deleted', function(r) {
                                       fngetdataOnBatchCodeEnter();
                                });
                            break;
                            case "50":
                                jAlert('Other type not deleted, Section have students.', 'Record not Deleted', function(r) {$('#txtbatchcode').focus()});
                                break;
                            case "0":
                            case "-1":
                                jAlert('Other type not deleted.', 'Record not Deleted', function(r) {}); 
                            break;
                        }
                    },
                    error: function(){
                         jAlert('Error occured while deleting record.'+msg, 'Error occured', function(r) {}); 
                    }
            });
      } 
       
    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
             Master >> Other Fee Detalis </span>--%>
        <div class="header" style="padding-left:38%;">
        <table style="font-size: 16px; font-family:Book Antiqua">
            <tr>
              <td id="g41" <%--style="display:none;"--%>>
                <a href="Othertypemaster.aspx" > <input type="radio" value="9" id="rbtmonth"  class="inputRadio" checked="checked"
                name="menu" onclick="window.open('Othertypemaster.aspx','_self');" />&nbsp;&nbsp;OTHER FEE TYPE&nbsp;&nbsp;</a>&nbsp;&nbsp;
              </td>
              <td id="g42" <%--style="display:none;"--%>>
                <a href="otherfeemaster.aspx"><input type="radio" value="3"  id="rbtcomputer" class="inputRadio" 
               name="menu" onclick="window.open('otherfeemaster.aspx','_self');" />&nbsp;&nbsp;OTHER FEE</a>
              </td>
             </tr>
          </table>
           </div>
    <div class="header" style="background-color:#D6E5F5;color:FloralWhite; font-family:Book Antiqua;padding-left:0px">
    <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" checked="checked" class="inputRadio" style="display:none;" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE<input
                    type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION--%>
                    </center>
    </div>
    <div class="form">
        <table class=" data-table " width="100%" id="table1" style=" font-family:Book Antiqua">
            <tr>
                <td colspan="2" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                    Other Fee Type&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfeetype"  class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" style="width:300px;" />
                </td>

               <td>
                   <div class="summary-sky-color" style="font-weight: bold; font-size: 12px; text-align: center;">
<%--                      <class="summary-sky-color" style="font-weight; font-size: 14px; text-align: center;"><b style="color:Red;">Note : </b> <span style="color:Green; font-size:medium;">This fee type will help you</span><span style="color:Red; font-size:medium;"> to get after pending fee report how manny </span> <br/> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <span style="color:Blue; font-size:medium;">student's have paid other fee and many have not paid.</span> </class>
--%>                     <b style="color:Red;"> Note :</b> "This fee type will help you to get pending and Paid report how many student's have paid  and many have not paid.</div>

               </td>

                
            </tr>
            
           
            <%--<tr>
                <td colspan="2" style="height: 5px;">
                </td>
            </tr>--%>
            <tr>
                <td colspan="3" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();<%--OnRadioClick(rbtnew);--%>" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:90%;display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 50%;">
                    <b>Other Type</b>
                </td>
                <td style="width: 5%;">
                <b>Update</b>
                </td>
                 <td style="width: 3%;" >
                <b>Delete</b>
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

