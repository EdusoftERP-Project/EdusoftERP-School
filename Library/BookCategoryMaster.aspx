<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookCategoryMaster.aspx.cs" Inherits="Library_BookCategoryMaster"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
        $(document).ready(function () {
            //           onclickMenu(17);            
            //$('#tableUpdation').hide();
            $('#designtable').hide();
            $('#tableUpdation').show();
            DisplayVendorInformation();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit')[0].value = "Update";

            //change disabeled if full rigths user not login.
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
            fnAccessApply(Controlarr);
            $('#txtcategoryName').focus();

            $('#txtcategoryName').bind('keyup', function (e) {
                if ($('#txtcategoryName')[0].value != "" && $('input[name=radiobutton]:checked').val() == "2") {
                    if ($('#txtcategoryName')[0].value.length >= 1) {
                        fngetCategory($('#txtcategoryName'));
                    }
                }
            });
            $('#txtcategoryName').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtcategoryName')[0].value != "") {
                            if ($('#txtcategoryName')[0].value.length < 3) {
                                fngetdataOnBatchCodeEnter();
                            }
                            else
                                fngetdatafordelete();
                        }
                    }
                }
            });
        });

        function GetMenusDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                data: '{Type: "' + 48 + '"}',
                success: function (msg) {
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "48")
                                pre = 1;
                            if (parseInt(ad) == "49")
                                pri = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 48; k < 50; k++) {
                                var b = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        b = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (b) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];
                        if (data == "BookCategoryMaster.aspx" && parseInt(pre) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Master/BookCategoryMaster.aspx";
                        else if (parseInt(pre) != "1" && parseInt(pri) == "1")
                            window.parent.location = "../Master/BookMaster.aspx";
                    }
                    else {
                        for (var k = 48; k < 50; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function OnRadioClick(ratio) {
            debugger;
            if (ratio.value == "2") {

                $('#designtable').hide();
                $('#tableUpdation').show();
                DisplayVendorInformation();
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";

            }
            else {
                $('#designtable').show();
                $('#tableUpdation').hide();
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);

            }


        }



        function DisplayVendorInformation() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BookCategoryMaster.aspx/DisplayCategoryInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#tableUpdation").find("tbody").empty();
                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        $("#tableUpdation").show();
                        $("#tableUpdation").find("tbody").append("<tr  class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td style='display:none;'>" + obj.BookCategoryID + "</td><td>" + obj.Category_Name + "</td><td>" + obj.Description + "</td><td><a href='javascript:void(0);' style='text-decoration: none;color:  blue;' onclick=UpdatePublication('" + obj.BookCategoryID + "')><b>Edit</b></a></td><td><a href='javascript:void(0);' style='text-decoration: none;color:  red;' onclick=PromptAlert('" + obj.BookCategoryID + "')><b>Delete</b></a></td></tr>");
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }
        function UpdatePublication(BookCategoryID) {
            debugger;
            jConfirm('edit?', 'Confirm Action', function (r) {
                if (r) {
                    UpdatePublication1(BookCategoryID);
                }
            });
        }
        function UpdatePublication1(BookCategoryID) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#tableAddition").show();
            $("#tableUpdation").hide();
            $('#table2').show();
            $("#txtdate").attr("disabled", true);
            $("#btnsubmit").val('Update');
            $('#designtable').show();
            UpdatePublication2(BookCategoryID);
        }
        function UpdatePublication2(BookCategoryID) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{BookCategoryID: '" + BookCategoryID + "'}",
                url: "BookCategoryMaster.aspx/EditCategory",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //$("#txtDate").val(JSON.parse(msg.d)[0].Date);
                    
                    $('#hiddenCategoryID').val(JSON.parse(msg.d)[0].BookCategoryID);
                    $("#txtcategoryName").val(JSON.parse(msg.d)[0].Category_Name);
                    $("#txtdescription").val(JSON.parse(msg.d)[0].Description);

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function GetExistingdetails(srid) {
            debugger;

            $.ajax
            ({
                type: "POST",
                url: "BookCategoryMaster.aspx/updaterecords",
                data: "{srd:'" + srid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {



                        if (srid == "0") {
                            deleteRow('Table2');
                            $('#Table2').show();
                            AddTableRowupdate('#Table2', msg);
                            $('#Table2').show();
                        }
                        else {
                            deleteRow('autocompletetable');
                            $('#autocompletetable').hide();
                            //  AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Records Not Found', 'Information Message', function (r) {
                            $('#txtdesignation').focus();
                        }
                        );
                    }
                },
                error: function (msg) {
                    jAlert('Records Not Found', 'Information Message', function (r) {
                        $('#txtdesignation').focus();
                    }
                        );

                }
            });
        }

        function AssignvalueTextBoxess(item) {

            $('#hiddenCategoryID')[0].value = item.ID;
            $('#txtcategoryName')[0].value = item.Category;
            $('#txtdescription')[0].value = item.Destination;
            $('#txtcategoryName').focus();
        }

        function update(srid) {
            debugger;

            $.ajax
            ({

                type: "POST",
                url: "BookCategoryMaster.aspx/updaterecords",
                data: "{srd:'" + srid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#designtable').show();
                        $('#Table2').hide();


                        AssignvalueTextBoxess(msg.d[0]);



                    }

                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            //                            $ ('#txtdancetype').focus();
                        });
                    }
                },
                error: function (msg) {

                    jAlert('Error', 'Error Message', function (r) { });
                }



            });

        }





        function AddTableRowupdate(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Category;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;


                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                var username = '<%= Session["UserName"] %>'

                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

                                        tds += "<a href='#' onclick='update(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                }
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






        function fngetCategory(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetCategory",
                data: "{Category:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $(control).autocomplete({ source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtdescription')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#hiddenCategoryID')[0].value = LTrim(RTrim(loc_array[2]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function fninsertCategory() {
            if ($('#txtcategoryName')[0].value == "") {
                jAlert('Please enter book category', 'Information Message', function (r) {
                    $('#txtcategoryName').focus();
                });
                return;
            }
            var ListDetails = [
               $('#txtcategoryName')[0].value,
               $('#txtdescription')[0].value,
               $('#hiddenCategoryID')[0].value,
               $('input[name=radiobutton]:checked').val()];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BookCategoryMaster.aspx/InsertupdateCategoryDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Book Category Details already exists.', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtcategoryName').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Book Category Details inserted.', 'Information Message', function (r) {
                                        window.location.href = "BookCategoryMaster.aspx";
                                    });
                                    break;
                                case "50":
                                    jAlert('Book Category Details updated.', 'Information Message', function (r) {
                                        window.location.href = "BookCategoryMaster.aspx";
                                    });
                                    break;
                                default:
                                    jAlert('Book Category Details not updated.', 'Information Message', function (r) {
                                        window.location.href = "BookCategoryMaster.aspx";
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting Book Category Details', 'Error Message', function (r) {
                                //ClearForm();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            //ClearForm();
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                    return;
                }
            });
        }

        function fnGetExistingDetails() {
            if ($('#txtcategoryName')[0].value == "") {
                jAlert('Please enter category', 'Information Message', function (r) {
                    $('#txtcategoryName').focus();
                });
                return;
            }

            var loc_array = $('#txtcategoryName')[0].value.split('|');
            $('#txtcategoryName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BookCategoryMaster.aspx/GetExistingCategoryDetails",
                data: "{CategoryName:'" + $('#txtcategoryName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtcategoryName').focus(); });

                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtbatchno').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {

            $('#hiddenCategoryID')[0].value = item.ID;
            $('#txtcategoryName')[0].value = item.BatchCode;
            $('#txtdescription')[0].value = item.BatchFor;
            $('#txtcategoryName').focus();
        }

        //on batchcode enter
        function fngetdatafordelete() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtcategoryName')[0].value.split('|');
            $('#txtcategoryName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BookCategoryMaster.aspx/GetExistingCategoryDetails",
                data: "{CategoryName:'" + $('#txtcategoryName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtcategoryName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtcategoryName').focus();
                }
            });
        }


        //on batchcode enter
        function fngetdataOnBatchCodeEnter() {
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');

            var loc_array = $('#txtcategoryName')[0].value.split('|');
            $('#txtcategoryName')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "BookCategoryMaster.aspx/GetExistingCategoryOnEnter",
                data: "{CategoryName:'" + $('#txtcategoryName')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                            } else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtcategoryName').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#autocompleteTable').hide();
                    $('#txtcategoryName').focus();
                }
            });
        }
        //add /del col in table
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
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
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].BatchFor;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                if (Access.toLowerCase() == "f")
                                    tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"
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

        function PromptAlert(CategoryID) {
            jConfirm('Are you sure, you want to delete this category', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletecategory(CategoryID);
                }
            });
        }
        function fndeletecategory(CategoryID) {
            $.ajax(
               {
                   type: "POST",
                   url: "BookCategoryMaster.aspx/DeleteCategory",
                   data: "{CategoryID:'" + CategoryID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "100":
                               jAlert('Category deleted successfully', 'Record Deleted', function (r) {
                                   window.location.href = "BookCategoryMaster.aspx";
                                   if ($('#txtcategoryName')[0].value != "") {
                                       if ($('#txtcategoryName')[0].value.length < 3) {
                                           fngetdataOnBatchCodeEnter();
                                       }
                                       else
                                           fngetdatafordelete();
                                   }
                               });
                               break;
                           case "50":
                               jAlert('Category not deleted,Category not exists.', 'Information Message', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Category not deleted.', 'Information Message', function (r) { window.location.href = "BookCategoryMaster.aspx"; });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
        }            
    </script>

    <%--script end--%>
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Library >> Book Category Master</span>
       <%--<input type="hidden" id="hiddenCategoryID" enableviewstate="true" />--%>
        <%--<div class="header" style="padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
       <%-- <tr>
            <td id="g48" style="display:none;">
            <a href="BookCategoryMaster.aspx" > 
            <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio" 
                    name="menu" onclick="window.open('BookCategoryMaster.aspx','_self');" />&nbsp;&nbsp;BOOK CATEGORY</a>&nbsp;&nbsp;
            </td>
            <td id="g49" style="display:none;">
            <a href="BookMaster.aspx">
            <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" 
                   name="menu" onclick="window.open('BookMaster.aspx','_self');" />&nbsp;&nbsp;LIBRARY BOOK</a>
           </td>
           </tr>
           </table>
           </div>--%>
    <div class="header" style="color:White;  font-family: Book Antiqua;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" style="display:none;" checked="checked" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%></center>
    </div>
    <div class="form">
        <input type="hidden" id="hiddenCategoryID" enableviewstate="true" />
        <table class="  data-table " id="designtable" style=" font-family: Book Antiqua; width:100% ">
            <tr>
                <td class="col-sm-2" align="right" id="catname" style="width: 40%;">
                    Category Name&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td align="left">
                    <input type="text" id="txtcategoryName"  
                        class="form-control input-sm" style="width: 250px;"/>
                </td>
            </tr>
            <tr id="trdescription">
                <td class="col-sm-2" align="right" id="desc" style="width: 40%;">
                    Description&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input type="text" id="txtdescription" class="form-control input-sm"  
                        style="width: 250px;" />
                </td>
            </tr>
            <tr id="trbutton">
                <td colspan="2" align="center">
                    <input type="button" id="btnsubmit" class="button btn-primary" value="Submit" onclick="fninsertCategory();" />
                    <input type="button" id="btnclear" class="button btn-danger" value="Clear" onclick="window.location='../Library/BookCategoryMaster.aspx'" />
                        <input  class="button btn-info" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;  font-family: Book Antiqua; ">
                  <tr style="color:Blue;">
                <td style="width: 5%;">
                    Sr No
                </td>
                <td style="width: 10%;">
                    Category Name
                </td>
                <td style="width: 25%;">
                    Description
                </td>
                <td style="width: 5%;">
                </td>
            </tr>
        </table>

  <table style="width: 100%; font-family: Book Antiqua; " class="data-table" id="tableUpdation" align="center"
        border="0">
        <thead>
              <tr style="color:Blue;">
                <td>
                   <b>Sr.No</b>
                </td>
                <td style="display:none;">
                    <b>Category Id</b>
                </td>
                <td>
                   <b> Category Name</b>
                </td>
                <td>
                   <b> Description</b>
                </td>
                <td>
                   <b> Update</b>
                </td>
                 <td>
                   <b> Delete</b>
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    </div>
</asp:Content>
