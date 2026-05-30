<%@ Page Language="C#" MasterPageFile="~/MasterF/SMS.master" AutoEventWireup="true"
    CodeFile="Group_Member_Master.aspx.cs" Inherits="SMS_Group_Member_Master"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="../css/StyleSheet.css" rel="stylesheet" type="text/css" />
    
    <link href="../App_Themes/Theme1/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    
    <script src="../Javascript/json2.js" type="text/javascript"></script>

    <link href="../App_Themes/Theme1/jquery.alerts.css" rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>

    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>

    <script type="text/javascript" language="javascript">
 $(document).ready(function() {
     $('#tddelete').hide();
         
 $('#txtgroupname').bind('keyup', function(e) {
                if($('#txtgroupname')[0].value!=""){
                    if($('#txtgroupname')[0].value.length  >=1 ){
                        fngetGroupName($('#txtgroupname'));
                    }
                }
                });
                
                $('#txtgroupname').bind('keydown', function(e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtgroupname')[0].value != "") {
                     var loc_array = $('#txtgroupname')[0].value.split('|');
                            $('#txtgroupname')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "2") {
                        //alert("Update");
                            fnGetExistingDetails();
                        }
                        else {
                       
                            addTableRow('#GroupTable', 0);
                        }
                    }
                }
            });
                
            });
         function fnGetExistingDetails() {
             debugger;
           // alert("fnGetExistingDetails");
            if ($('input[name=radiobutton]:checked').val() == "2") {
//                if($('#txtgroupname')[0].value!=""){
                if ($('#txtgroupname')[0].value == "") {
               // alert ("aa "+$('#hiddentext')[0].value);
                    $.ajax({
                        type: "POST",
                        url: "Group_Member_Master.aspx/GetExistingGroupDetails",
                        //                        data: "{groupname:'" + $('#txtgroupname')[0].value + "'}",
                        data: "{}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            if (msg.d.length > 0) {
                                //AssignvalueTextBoxes(msg.d[0]);
                                addTableRowwithvalue('#GroupTable', msg);
                            } else {
                                deleteRow('GroupTable', 0);
                                jAlert('Record not found', 'Information Message', function (r) { $('#txtgroupname').focus(); });

                            }
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) { deleteRow('GroupTable', 0); $('#txtgroupname').focus(); });
                        }
                    });
                }
                else{
                    $('#txtbatchcode').focus();
                }
            }
        }
        function addTableRowwithvalue(jQtable, msg) {
       // alert("aa");
            deleteRow('GroupTable', 0);
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length - 1;
                //alert(""+ msg.d[z].GroupMemberId);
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += createcheckBox(count, "_" + count);
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%; 'align='center'>";
                               // tds += count;
                                tds += "<input  name='groupmemberid' id='groupmemberid_" + count + "' type='text' value='" + msg.d[z].GroupMemberId + "' readonly='readonly' style='width:40px;display:none;'/></td>";
                                
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:15%;'align='left' >";
                                 tds +="<input type='text' onFocus='DoFocus(this);' onBlur='onBlurvalidation(this)' name='name' id=txtname_"+count+" style='width:250px;text-transform:uppercase;'   value='"+ msg.d[z].GroupMemberName+"' />";
                               // tds += createTextboxwithvalue(count, "name", "90px", msg.d[z].GroupMemberName);
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:15%;'align='left' >";
                                 id='txtNumeric" + fieldName + "_"+count+"' 
                              tds += "<input  name='phoneno' id='txtNumericphoneno_"+count+"' onBlur='onBlurvalidationphone(this);' maxlength='10' onfocus='fnNumericvalidation(this);' type='text' value='"+msg.d[z].GroupMemberPhoneNo+"' class='inputText' style='width:150px;'/></td>";
                              //  <input type='text' onkeydown='fnNumericvalidation(this);' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='" + fieldName + "' id='txtNumeric" + fieldName + "_"+count+"' style='width:"+width+"' maxlength='"+maxlength+"'  value='' />"
                                //tds += createNumericTextboxwithvalue(count, "phoneno", "200px","10", msg.d[z].GroupMemberPhoneNo);
                                tds += "</td>";
                                tds += "<td><td>";
                                break;
//                             case 5:
//                                tds += "<td style='width:5%;'align='left' >";
//                                 tds += "<input  name='groupmemberid' id='groupmemberid_"+count+"' type='hidden' value='"+msg.d[z].GroupMemberId+"' style='width:40px;'/></td>";
//                                //tds += createTextboxwithvalueHiddent(count, "GroupMemberId", "90px", msg.d[z].GroupMemberId);
//                                tds += "</td>";
//                                break;
                               case 4:
                                   tds += "<td style='width:5%;background: repeat;'align='center' >";
                                tds += "<a href='#' onclick='PromptAlert("+msg.d[z].GroupMemberId+")' class='table-delete'>Delete</a>"
                                tds += "</td>";
                                tds += "<td><td>";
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
            //add keydownenven to textbox
            $('#GroupTable input:text').each(function(index) {
                var textbox = $(this)[0];
                //keypress(textbox);
            });
            
        }
        function PromptAlert(ID){
            jConfirm('Are u sure, wants to delete this Group Member.', 'Prompt for deletion', function(r){
                if(r){
                    fndeletegroupmember(ID);
                }
            });  
        }
        
        function fndeletegroupmember(ID){
           $.ajax(
               {
                    type:"POST",
                    url:"Group_Member_Master.aspx/DeleteMemberGroup",
                    data: "{groupmemberid1:" + ID+ "}",
                    contentType:"application/json; charset=utf-8",
                    dataType:"json",
                    success:function(msg){
                        switch(msg.d)
                        {
                            case "100":
                                jAlert('Group Member deleted successfully', 'Record deleted', function(r) {
                                    fnGetExistingDetails();
                                });
                            break;
                            case "0":
                            case "-1":
                                jAlert('Group Member not deleted.', 'Record not deleted', function(r) {}); 
                            break;
                        }
                    },
                    error: function(){
                         jAlert('Error occured while deleting record.'+msg, 'Error occured', function(r) {}); 
                    }
            });
      }  
    function createcheckBox(count, fieldName) {
            var checkbox = "<input type='checkbox' name=checkbox" + count + " id='chk" + fieldName + "' value='' /> ";
            return checkbox;
        }
        
        function fnNumericvalidation(control){
            $(control).bind('keydown', function(e) {
                var key = e.which;
                if (
                    (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                    (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                    (key == 37) || (key == 39) || (key == 46)) {
                        return true;
                    }
                    else {
                        return false;
                    }
            });
        }
       
        
        function fninsertmember()
        {
            var table = document.getElementById('GroupTable');
            
            var count = table.rows.length

            if (count == 2) {
                alert('Please add Member details.');
                $('#txtgroupname').focus();
                return;
            }
            debugger;
            var result="";
            var rows = $('#GroupTable tr:gt(0)');
            
            //if update then delete the record
            //if ($('input[name=radiobutton]:checked').val() == "2")
           //     FunctionDelete();
             //alert("aa");
            rows.each(function (index) {
                var name = "", phoneno = "", groupmemberid = "";
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text" || this.childNodes[0].type == "hidden") {
                            if (this.childNodes[0].name == "name") {
                                name = this.childNodes[0].value;
                                if (name == "") {
                                    jAlert('Please enter Name', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }
                            else if (this.childNodes[0].name == "phoneno") {

                                phoneno = this.childNodes[0].value;
                                //  alert("Phone Number "+phoneno )

                                if (phoneno == "") {
                                    jAlert('Please Enter Valid Phone Number', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                            }

                            else if (this.childNodes[0].name == "groupmemberid") {

                                groupmemberid = this.childNodes[0].value;
                                //alert("groupmemberid Number "+groupmemberid )

                                //alert("dddd");

                            }

                        }

                        if (name != "" && phoneno != "") {
                            debugger;
                            // alert("aaasuhas"+groupmemberid);

                            var ListDetails = [
                    $('#txtgroupname')[0].value,
                    $('#hiddentgroupid')[0].value,
                    name,
                    phoneno,
                    $('input[name=radiobutton]:checked').val(),
                    groupmemberid];

                            var jsonText = JSON.stringify({ ilist: ListDetails });

                            //call ajax methode tom update
                            $.ajax({
                                type: "POST",
                                data: jsonText,
                                url: "Group_Member_Master.aspx/InsertupdateMemberDetails",
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                async: false,
                                success: function (msg) {
                                    //alert("ssss");
                                    result = msg.d;
                                },
                                error: function (msg) {
                                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                        //ClearForm();
                                    });
                                    return;
                                }
                            });
                        }
                    }

                });
            });
                if (result != "Error") 
                {
                    if (result != "null" && result != null) 
                    {
                        if (result == "-2") 
                        {
                            jAlert('Member Phone Number already exists.', 'Information Message', function(r) {
                                $('#btnsubmit').prop('disabled', null);
                                $('#txtgroupname').focus();
                            });
                        }
                        else 
                        {
                            switch ($('input[name=radiobutton]:checked').val()) 
                            {
                                case "1":
                                    jAlert('Member details inserted.', 'Information Message', function(r) {
                                        // $('#txtgroupname')[0].value = msg.d;
                                       //OnRadioClick(rbtnew);
                                    });
                                    OnRadioClick(rbtnew);
                                    break;
                                case "2":
                                    jAlert('Member details updated Duplicate entry Descards Changes ', 'Information Message', function(r) {
                                         $('#txtgroupname').focus();
                                        OnRadioClick(rbtnew);
                                    });
                                   // OnRadioClick(rbtnew);
                                    break;
                                default:
                                    jAlert('Member details  not updated.', 'Information Message', function(r) {
                                        // $('#txtgroupname').focus();
                                    });
                                    break;
                            }
                        }
                    }
                    else 
                    {
                        jAlert('Error occured while inserting Member details', 'Error Message', function(r) {
                            $('#txtgroupname').focus();
                        });
                        return;
                    }
                }
                else {
                    jAlert('Error occured while inserting Member details', 'Error Message', function(r) {
                        $('#txtgroupname').focus();
                    });
                    return;
                }
            }
      
     
        
   function addTableRow(jQtable, count) 
    {
           
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            var count = table.rows.length - 1;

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
                            tds += "<td style='width:10%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;'align='center'>";
                            //tds += count;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='left' >";
                            tds +="<input type='text' onFocus='DoFocus(this);' onBlur='onBlurvalidation(this)' name='name' id=txtname_"+count+" style='width:300px;text-transform:uppercase;' value='' />";
                            //tds += createTextbox(count, "name", "120px", '');
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            tds+="<input type='text' onkeydown='fnNumericvalidation(this);' onFocus='DoFocus(this);' onBlur='onBlurvalidationphone(this);' name='phoneno' id='txtNumericphoneno_"+count+"' style='width:120px' maxlength='10'  value='' />"
                            //tds += createNumericTextbox(count, "phoneno", "200px", '10');
                            
                            tds += "</td>";
//                            tds += "<td style='width:10%;'align='center' ></td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;'align='left' >";
                            tds+="<input type='text' onkeydown='fnNumericvalidation(this);' onFocus='DoFocus(this);' onBlur='onBlurvalidationphone(this);' name='phoneno' id='txtNumericphoneno_"+count+"' style='width:120px' maxlength='10'  value='' />"
                            //tds += createNumericTextbox(count, "phoneno", "200px", '10');
                            
                            tds += "</td>";
//                            tds += "<td style='width:10%;'align='center' ></td>";
                            break;
                        case 5:
                            tds += "<td style='width:10%;'align='left' >";
                            tds+="<input type='text' onkeydown='fnNumericvalidation(this);' onFocus='DoFocus(this);' onBlur='onBlurvalidationphone(this);' name='phoneno' id='txtNumericphoneno_"+count+"' style='width:120px' maxlength='10'  value='' />"
                            //tds += createNumericTextbox(count, "phoneno", "200px", '10');
                            
                            tds += "</td>";
//                            tds += "<td style='width:10%;'align='center' ></td>";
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
            //add keydownenven to textbox
            $('#CodeTable tr:last input:text').each(function(index) {
                var textbox = $(this)[0];
                
               // keypress(textbox);
            });
        }
        function onBlurvalidation(obj)
        {
            
            if ($("#"+obj.id)[0].value == "") 
            {
               jAlert('Please Enter Name', 'Information Message', function(r) {
                       $("#"+obj.id).focus();
                    });
                    return 
            } 
        }
         function onBlurvalidationphone(obj) 
         {  
         
            // alert(""+$("#"+obj.id)[0].value);
                var filter = new RegExp("^[0-9]{10}$");
                if (filter.test($("#"+obj.id)[0].value)) 
                {
                
                }
                else
                {
                    //alert("Obkject "+obj.id)
                    jAlert('Please Enter Valid phone number.', 'Information Message', function(r) {
                       $("#"+obj.id).focus();
                    });
                    return
                }
              
                
         }

         function OnRadioClick(ratio) {
             debugger;
        // alert("aa"+ratio.value);
        //  $('#txtgroupname').focus();
           // $('#hiddenCode')[0].value = "";
            deleteRow('GroupTable', 0);
            $('#txtgroupname')[0].value="";
//            $('#GroupTable input:text,textarea').each(function(index) {
//                var textbox = $(this)[0];
//                textbox.value = "";

//            });
           
            $('#btnsubmit').prop('disabled', null);
          

            if (ratio.value == "2") {
            
                $('#AddRemoveRows').hide();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                // Groupname
                $('#Groupname').hide();
                $('#tddelete').show();
                fnGetExistingDetails();
                
            }
            else {
                $('#AddRemoveRows').show();
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                //alert("aa");
                //  tddelete
                $('#tddelete').hide();
            }
             $('#txtgroupname').focus();
        }
        function deleteRow(tableID, isCheck) {
      //  alert("delete");
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 2; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }
        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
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
                           $('#txtgroupname')[0].value =  LTrim(RTrim(loc_array[0]));
                             $('#hiddentgroupid')[0].value = LTrim(RTrim(loc_array[1]));
                             //alert( "ID "+$('#hiddentext')[0].value);
//                            $('#txtgroupname')[0].value = loc_array[0];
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
//    function LTrim(value) {
//            var re = /\s*((\S+\s*)*)/;
//            return value.replace(re, "$1");
//        }

//        function RTrim(value) {
//            var re = /((\s*\S+)*)\s*/;
//            return value.replace(re, "$1");
//        } 
//        
//        function DoBlur(fld) {
//            fld.className = 'normalfld';
//        }

//        function DoFocus(fld) {
//            fld.className = 'focusfld';
//        }  
    </script>

    <div>
        <input type="hidden" id="hiddentgroupid" enableviewstate="true" />
        <table class="data-table" align="center">
            <tr>
                <td align="center" class="pageheader" valign="middle" width="30%">
                    &nbsp
                </td>
                <td align="center" class="pageheader" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />
                    &nbsp;&nbsp;ADDITION&nbsp;&nbsp;&nbsp;&nbsp;
                    <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />
                    &nbsp;&nbsp;UPDATION
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%;" align="center">
            <tr align="center" id="Groupname">
                <td class="Label" width="20%">
                    &nbsp &nbsp&nbsp
                </td>
                <td class="Label" align="left">
                    Group Name
                </td>
                <td colspan="3">
                    <input id="txtgroupname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 50%;" />
                </td>
            </tr>
        </table>
        <table id="AddRemoveRows">
            <tr>
                <td colspan="3" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow('#GroupTable',1)"
                        style="height: 20px; width: 30px; text-align: center;" title='Add Group details'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('GroupTable',1)"
                        style="height: 20px; width: 30px; text-align: center;" title='Remove checked enter Group details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
        </table>
        <table class="data-table" id="GroupTable">
            <tr>
                <td class="Label" style="width: 5%;" align="center">
                </td>
                <td class="Label" style="width: 5%;" align="center">
                    <%--Member ID--%>
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Name
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Phone_No(Self)
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Phone_No(Father)
                </td>
                <td class="Label" style="width: 10%;" align="center">
                    Phone_No(Mother)
                </td>
                <td class="Label" style="width: 10%;" align="center" id="tddelete">
                    Delete
                </td>
            </tr>
            <tr>
                <td class="Label">
                </td>
                <td class="Label">
                </td>
                <td class="Label">
                </td>
                <td class="Label">
                </td>
                <td class="Label">
                </td>
                <td class="Label">
                </td>
                
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;">
                </td>
                <td style="width: 5%;">
                    Group ID
                </td>
                <td style="width: 10%;">
                    Group Name
                </td>
                <td style="width: 25%;">
                    Group Description
                </td>
                <td style="width: 5%;">
                delete
                </td>
                <td style="width: 5%;">
                
                </td>
            </tr>
        </table>
        <table class="data-table" align="center">
            <tr>
                <td colspan="4" width="41%" align="left">
                </td>
                <td align="center">
                    <input class="btn-success" id="btnsubmit" value="Submit" type="button" onclick="fninsertmember();" />
                    <input class="btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="btn-info" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
