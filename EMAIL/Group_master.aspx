<%@ Page Language="C#" MasterPageFile="~/MasterF/MAIL.master" AutoEventWireup="true"
    CodeFile="Group_master.aspx.cs" Inherits="SMS_Group_master"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
<link href="../App_Themes/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {

           // fngetdata();
            //--------- for Search-----------
//            $('#txtgroupname').focus();
//            $('#txtgroupname').bind('keyup', function (e) {
//                if ($('#txtgroupname')[0].value != "") {
//                    if ($('#txtgroupname')[0].value.length >= 1) {
//                        //if($('input[name=radiobutton]:checked').val()=="2")
//                        fngetGroupName($('#txtgroupname'));
//                    }
//                }
//            });
//            $('#txtgroupname1').bind('keyup', function (e) {
//                if (LTrim($('#txtgroupname1')[0].value) != "") {
//                    if ($('#txtgroupname1')[0].value.length >= 1) {
//                        fngetdata();
//                    }
//                }
//            });

//            $('#txtgroupname1').bind('keydown', function (e) {
//                var key = e.which;
//                if (key == 13) {
//                    e.preventDefault();
//                    if (LTrim($('#txtgroupname1')[0].value) == "")
//                        fngetdata();
//                }
//            });
            //--------- for Search-----------

        });
        function LTrim(value) {
            var re = /\s*((\S+\s*)*)/;
            return value.replace(re, "$1");
        }

        function RTrim(value) {
            var re = /((\s*\S+)*)\s*/;
            return value.replace(re, "$1");
        }
    function fngetGroupName(control)
    {
       // alert ("aa");
          $.ajax({
                type: "POST",
                url: "Group_master.aspx/GetGroupName",
                data: "{groupname:'"+$(control)[0].value+"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
              //  alert("ss")
                    $(control).autocomplete({ source: msg.d,
                        select: function(event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtgroupname')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtgroupid')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtgroupdescrptn')[0].value = LTrim(RTrim(loc_array[2]));
                           return false;
                        }
                    });
                },
                error: function(msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function(r) {
                    });
                    return;
                }
            });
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
                                tds += "<td style='width:5%; display:none;'align='left' >";
                                tds += msg.d[z].GroupId1;                                        
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].GroupName1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GroupDescription1;
                                tds += "</td>";
                                break;
                             case 4:
                                tds += "<td style='width:5%;' >";
                                tds += "<a href='#' onclick='UpdateRecord("+msg.d[z].GroupId1+")' class='table-edit'></a>"
                                tds += "</td>";
                                break;    
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<a href='#' onclick='PromptAlert("+msg.d[z].GroupId1+")' class='table-delete'></a>"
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
         function PromptAlert(ID){
            jConfirm('Are u sure, wants to delete this Group.', 'Prompt for deletion', function(r){
                if(r){
                    fndeletegroup(ID);
                }
            });  
        }
        function fndeletegroup(ID){
           $.ajax(
               {
                    type:"POST",
                    url:"Group_master.aspx/DeleteGroup",
                    data:"{GroupId:'"+ID+"'}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        switch(msg.d)
                        {
                            case "100":
                                jAlert('Group deleted successfully', 'Record deleted', function(r) {
                                    fngetdata();
                                });
                            break;
                            case "0":
                            case "-1":
                                jAlert('Group not deleted.', 'Record not deleted', function(r) {}); 
                            break;
                        }
                    },
                    error: function(){
                         jAlert('Error occured while deleting record.'+msg, 'Error occured', function(r) {}); 
                    }
            });
      }  
        function UpdateRecord(ID){
      
            deleteRow('autocompleteTable');
            $('#autocompleteTable').hide();
            $('#table1').show();
            $('#table2').hide();
            $('#txtgroupid')[0].value=ID;
             // alert ("hello"+ID);
            fnGetExistingDetails();
            
       }
         function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "Group_master.aspx/GetExistingGroupDetails",
                data: "{GroupId:'" + $('#txtgroupid')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d.length > 0) {
                        $('#btnsubmit')[0].value = "Update";
                        $('#txtgroupname').focus();
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                    jAlert('Record not found', 'Information Message', function(r) { fngetdata(); });

                    }
                },
                error: function() {
                jAlert('Loading Error', 'Error Message', function(r) { $('#txtboradname').focus(); }); 
                }
            });
        }
        function AssignvalueTextBoxes(item) {
            $('#hiddenCode')[0].value = item.GroupId1
            $('#txtgroupid')[0].value = item.GroupId1;

            $('#txtgroupname')[0].value = item.GroupName1;
            $('#txtgroupdescrptn')[0].value = item.GroupDescription1;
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
        function OnRadioClick(ratio) {
            debugger;
            //alert ("chkEvn"+ratio.value);
            $('#hiddenCode')[0].value = "";
             $('#txtgroupname1')[0].value = "";
            $('#table1 input:text,textarea').each(function(index) {
                var textbox = $(this)[0];
                textbox.value = "";
            });
             
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "2") {
           // alert("a");
                $('#table2').show();
                $('#table1').hide();
                //  fngetdata();
                fngetdata();
                $('#txtgroupname1').hide();
                $('#txtgroupname1').focus(); 
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);     
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtgroupid')[0].value = '000';
                $('#txtgroupid').attr('readonly', 'readonly');
                 $('#autocompleteTable').hide();
                 $('#table1').show();
                 $('#table2').hide();
                $('#txtgroupname').focus();
            }

        }

        function fngetdata() {
            debugger;
               // alert ("a\get");
                deleteRow('autocompleteTable');
                $.ajax({
                    type: "POST",
                    url: "Group_master.aspx/GetGroupDetails",
                    //data: "{groupname:'"+$('#txtgroupname1')[0].value+"'}",
                    data: "{}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        //alert("details");
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#autocompleteTable').show();
                                    $('#table1').hide();
                                    $('#table2').show();
                                    addTableRow('#autocompleteTable', msg);

                                    //  $('#txtboardname1').focus();                           
                                } else {
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#txtgroupname1').focus();
                                        // $('#autocompleteTable').hide();
                                        //$('#table1').show();$('#table2').hide();
                                    });
                                }
                            }
                        }
                    },
                    error: function (msg) {
                        alert(msg.d);
                        $('#autocompleteTable').hide();
                        $('#table1').show(); $('#table2').hide();
                    }
                });
                
                
          }
    function fninsertGroup()
    {
       // alert("sub");
         if ($('#txtgroupname')[0].value == "") {
                jAlert('Please enter Group Name', 'Information Message', function(r) {
                $('#txtgroupname').focus();
                });
                return;
            }
            if ($('#txtgroupdescrptn')[0].value == "") {
                jAlert('Please enter Group Description', 'Information Message', function(r) {
                $('#txtgroupdescrptn').focus();
                });
                return;
            }
            
            var ListDetails = [
                $('#txtgroupid')[0].value,
                $('#txtgroupname')[0].value,
                $('#txtgroupdescrptn')[0].value,
                $('input[name=radiobutton]:checked').val()];

            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Group_master.aspx/InsertupdateGroupDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function(msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    jAlert('Group Name already exists.', 'Information Message', function(r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcode').focus();
                                    });
                                }
                                else {
                                    switch ($('input[name=radiobutton]:checked').val()) {
                                        case "1":
                                            jAlert('Group details inserted.. Group Code:' + msg.d, 'Information Message', function(r) {
                                                $('#txtcode')[0].value = msg.d;
                                            });
                                            break;
                                        case "2":
                                            jAlert('Group details updated.', 'Information Message', function(r) {
                                                //$('#txtcode').focus();
                                                fngetdata();
                                            });
                                            break;
                                        default:
                                            jAlert('Group details  not updated.', 'Information Message', function(r) {
                                                $('#txtcode').focus();
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Group details', 'Error Message', function(r) {
                                    $('#txtcode').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Group details', 'Error Message', function(r) {
                                $('#txtcode').focus();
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
    
    
    </script>
    
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <div class="RightColumn1" align="center">
        <table class="data-table" align="center">
            <tr align="center">
                <%--<td  align="center" class="pageheader" valign="middle" width="30%">&nbsp</td>--%>
                <td align="left" style="text-align: center;background: white; color: black;" class="pageheader" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton" style="font-family:Book Antiqua;"
                        onclick="OnRadioClick(this);" />
                    &nbsp;&nbsp;ADDITION&nbsp;&nbsp;&nbsp;&nbsp;
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton" style="font-family:Book Antiqua;"
                        onclick="OnRadioClick(this);" />
                    &nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td class="Label" align="right" style="font-family:Book Antiqua;">
                    Group ID&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtgroupid" onfocus="" onblur="" class="inputText" readonly="readonly"
                        value="000" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="font-family:Book Antiqua;">
                    Group Name&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtgroupname" onfocus="" onblur="" class="inputText" style="width: 70%;" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="font-family:Book Antiqua;">
                    Group Description&nbsp;&nbsp;
                </td>
                <td colspan="3">
                    <input id="txtgroupdescrptn" onfocus="" onblur="" class="inputText" style="width: 100%;" />
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="btn btn-primary btn-lg" id="btnsubmit" value="Submit" type="button" onclick="fninsertGroup();" />
                    <input class="btn btn-primary btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                     <input class="btn-btn-primary btn-lg" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%; display: none;" id="table2">
            <tr>
                <td class="Label">
                    <%--<div style="font-family:Book Antiqua;" align="right">Group Name&nbsp;</div>--%>
                </td>
                <td>
                    <input id="txtgroupname1" onfocus="" onblur="" class="inputText" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;">
                Sr No.
                </td>
                <%--<td style="width: 5%;">
                    Group ID
                </td>--%>
                <td style="width: 10%;">
                    Group Name
                </td>
                <td style="width: 25%;">
                    Group Description
                </td>
                <td style="width: 5%;"> 
                Edit
                </td>
                <td style="width: 5%;">
                Delete
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
