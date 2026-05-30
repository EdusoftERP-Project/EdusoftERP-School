<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BookTypeMaster.aspx.cs" Inherits="Library_BookTypeMaster" %>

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
        $(document).ready(function () {
            debugger;

//            $('#txtdate1')[0].value = fngetDate();
//            $("#txtdate1").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            GetCategoryname();
            //        GetMenusDetails();
            $('#txtbooktype').focus();
            $('#txtbooktype').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "2") {
                        fngetdataOnBookTypeEnter('#txtbooktype');
                    }
                }
            });


            //$("#rbtnew").attr("checked", true);

            $("#ddlcategoryname").focus();

            if ($("#rbtnew").is(":checked")) {
                $("#table1").show();
                $("#tableUpdation").hide();

                $("#btnSubmit").show();
                $("#btnUpdate").hide();

                $("#ddlcategoryname").focus();
            }
            else {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#table1').hide();
                $('#tableUpdation').show();
                UpdateBookmaster();
            }

            $("#rbtnew").on("change", function () {
                debugger;
                if ($("#rbtnew").is(":checked")) {
                    $("#table1").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                    $("#ddlcategoryname").focus();
                }
                else {
                    $("#table1").hide();
                   // $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                }
            });

            $("#rbtexisting").on("change", function () {
                debugger;
                if ($("#rbtexisting").is(":checked")) {
                    $("#table1").hide();
                    $("#tableUpdation").show();

                    $("#btnSubmit").hide();
                    $("#btnUpdate").show();
                  
                  //  UpdateBookmaster();
                }
                else {
                    $("#table1").show();
                    $("#tableUpdation").hide();

                    $("#btnSubmit").show();
                    $("#btnUpdate").hide();
                }
            });



            var Controlarr = new Array("#btnsubmit", "", "#rbtdeletion", "", "");
            fnAccessApply(Controlarr);
            $('#txtbooktype').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('input[name=radiobutton]:checked').val() == "3") {
                        if ($('#txtbooktype')[0].value != "") {
                            if ($('#txtbooktype')[0].value.length > 0) {
                                fngetdataOnBookTypeEnter('#txtbooktype');
                            }
                            else
                                fngetdatafordelete('#txtbooktype');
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
                data: '{Type: "' + 45 + '"}',
                success: function (msg) {
                    if (msg.d.length > 0) {
                        var id = "", pre = 0, pri = 0, sec = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "45")
                                pre = 1;
                            if (parseInt(ad) == "46")
                                pri = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(pre) == "1") {
                            for (var k = 45; k < 47; k++) {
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
                        if (data == "BookTypeMaster.aspx" && parseInt(pre) == "1")
                            return false;

                        if (parseInt(pre) == "1")
                            window.parent.location = "../Master/BookTypeMaster.aspx";
                        else if (parseInt(pre) != "1" && parseInt(pri) == "1")
                            window.parent.location = "../Master/Booktypefeemaster.aspx";
                    }
                    else {
                        for (var k = 45; k < 47; k++) {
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
        function fnGetExistingDetails(ID) {
            $.ajax({
                type: "POST",
                url: "BookTypeMaster.aspx/GetExistingBatchDetails",
                data: "{ID: '" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        if (ID == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                            $('#table1').hide();
                            $('#table2').hide();
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtorgid').focus(); });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
                }
            });
        }
        function OnRadioClick(ratio) {
            debugger;
            //            if (ratio.val == "1") {
            //                $('#table1').show();
            //                $('#ddlcategoryname').focus();
            //               $('#tableUpdation').hide();
            //                deleteRow('tableUpdation');
            //            }
            //            else 
            //            {
           // $('#tableUpdation').show();
           // $('#table1').hide();

            if (ratio.value == "2") {
                debugger;
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#table1').hide();
                $('#tableUpdation').show();
                UpdateBookmaster();
               // UpdateBookmaster();
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
               // $('#tableUpdation').show();
                  $('#table1').show();
               // $('#rbtnew').attr('checked', 'checked');
                  $('#rbtnew').attr('checked', 'checked');
                  $('#rbtexisting').prop('checked', null);
              //   $('#rbtnew').attr('checked', null);
                $('#txtbooktype').focus();
              //  $('#table1').show();
                $('#ddlcategoryname').focus();
               // $('#tableUpdation').hide();
              //  deleteRow('tableUpdation');
            }
            //}
        }
        function fninsertBatch() {
            debugger;
            if ($('#txtbooktype')[0].value == "") {
                jAlert('Please enter Book type', 'Information Message', function (r) {
                    $('#txtbooktype').focus();
                });
                return;
            }
            var ListDetails = [
		   $('#txtbooktype')[0].value,
		   $('input[name=radiobutton]:checked').val(),
		   $('#hiddenID')[0].value];
            $('#btnsubmit').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BookTypeMaster.aspx/InsertupdateOtherFeeDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    switch (msg.d) {
                        case "150":
                            jAlert('Book Type Inserted successfully', 'Record Inserted', function (r) {
                                window.location.href = "BookTypeMaster.aspx";
                            });
                            break;
                        case "-150":
                            jAlert('Book Type Updated successfully', 'Record Updated', function (r) {
                                window.location.href = "BookTypeMaster.aspx";
                            });
                            break;
                        case "":
                            jAlert('Error Description', 'Error Description', function (r) {
                                window.location.href = "BookTypeMaster.aspx";
                            });
                            break;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                    return;
                }
            });
        }

//        function AssignvalueTextBoxes(item) {
//            $('#hiddenID')[0].value = item.ID;
//            $('#txtbooktype')[0].value = item.UniformType;
//            $('#table1').show();
//         //   $('#table2').show();
//        }
//        function fngetdatafordelete(control) {
//            $('#autocompleteTable').show();
//            deleteRow('autocompleteTable');
//            $.ajax({
//                type: "POST",
//                url: "BookTypeMaster.aspx/GetExistingotherDetails",
//                data: "{ID:'" + $(control)[0].value + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    if (msg != "null" && msg != null) {
//                        if (msg.d != "null" && msg.d != null) {
//                            if (msg.d.length > 0) {
//                                addTableRow('#autocompleteTable', msg);
//                            }
//                            else {
//                                jAlert('Record not found.', 'Information Message', function (r) {
//                                    $(control).focus();
//                                });
//                            }
//                        }
//                    }
//                },
//                error: function (msg) {
//                    $('#autocompleteTable').hide();
//                    $(control).focus();
//                }
//            });
//        }
//        function fngetdataOnBookTypeEnter(control) {
//            $('#autocompleteTable').show();
//            deleteRow('autocompleteTable');
//            $.ajax
//		({
//		    type: "POST",
//		    url: "BookTypeMaster.aspx/GetExistingOtherDetailsOnEnter",
//		    data: "{Type:'" + $(control)[0].value + "'}",
//		    contentType: "application/json; charset=utf-8",
//		    dataType: "json",
//		    success: function (msg) {
//		        if (msg != "null" && msg != null) {
//		            if (msg.d != "null" && msg.d != null) {
//		                if (msg.d.length > 0) {
//		                    addTableRow('#autocompleteTable', msg);
//		                } else {
//		                    jAlert('Record not found.', 'Information Message', function (r) {
//		                        $(control).focus();
//		                    });
//		                }
//		            }
//		        }
//		    },
//		    error: function (msg) {
//		        $('#autocompleteTable').hide();
//		        $(control).focus();
//		    }
//		});
//        }
//        function addTableRow(jQtable, msg) {
//            var table = document.getElementById(jQtable.replace('#', ''));
//            jQtable = $(jQtable);
//            for (var z = 0; z < msg.d.length; z++) {
//                var count = table.rows.length;
//                jQtable.each(function () {
//                    var $table = $(this);
//                    var n = $('tr:last td', this).length + 1;
//                    var tds;
//                    if (((count) % 2) === 0)
//                        tds = "<tr class='odd'>";
//                    else
//                        tds = "<tr class='even'>";
//                    for (var i = 0; i < n; i++) {
//                        switch (i) {
//                            case 0:
//                                tds += "<td style='width:5%;'align='center'>";
//                                tds += count;
//                                tds += "</td>";
//                                break;
//                            case 1:
//                                tds += "<td style='width:5%;'align='left' >";
//                                tds += msg.d[z].Address;
//                                tds += "</td>";
//                                break;
//                            case 2:
//                                var Access = '<%= Session["Access"] %>';
//                                tds += "<td style='width:5%;'align='center' >";
//                                if ($('input[name=radiobutton]:checked').val() == "2") {
//                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
//                                        tds += "<a href='#' onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
//                                }
//                                else {
//                                    if (Access.toLowerCase() == "f")
//                                        tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"
//                                }
//                                tds += "</td>";

//                                break;
//                        }
//                    }
//                    tds += '</tr>';

//                    if ($('tbody', this).length > 0) {
//                        $('tbody', this).append(tds);
//                    }
//                    else {
//                        $(this).append(tds);
//                    }
//                });
//            }
//        }
//        function deleteRow(tableID) {
//            try {
//                var table = document.getElementById(tableID);
//                var rowCount = table.rows.length;
//                for (var i = 1; i < rowCount; i++) {
//                    var row = table.rows[i];

//                    table.deleteRow(i);
//                    rowCount--;
//                    i--;
//                }
//            }
//            catch (e) {
//                alert(e);
//            }
//        }
        function PromptAlert(ID) {
            jConfirm('Are You Sure, You Want To Delete This Book Details', 'Prompt for deletion', function (r) {
                if (r) {
                    fndeletebatch(ID);
                }
            });
        }
        function fndeletebatch(ID) {
            $.ajax
	   ({
	       type: "POST",
	       url: "BookTypeMaster.aspx/Deletebatch",
	       data: "{ID:'" + ID + "'}",
	       contentType: "application/json; charset=utf-8",
	       dataType: "json",
	       success: function (msg) {
	           switch (msg.d) {
	               case "100":
	                   jAlert('Book Details deleted successfully', 'Record Deleted', function (r) {
	                       window.location.href = "BookTypeMaster.aspx";
	                       $('#autocompleteTable').show();
	                       deleteRow('autocompleteTable');
	                       fngetdataOnBookTypeEnter('#txtbooktype');
	                   });
	                   break;
	               case "50":
	                   jAlert('Book Details not deleted, Section have students.', 'Record not Deleted', function (r) { $('#txtbatchcode').focus() });
	                   break;
	               case "0":
	               case "-1":
	                   jAlert('Book Details not deleted.', 'Record not Deleted', function (r) { window.location.href = "BookTypeMaster.aspx"; });
	                   break;
	           }
	       },
	       error: function () {
	           jAlert('Error occured while deleting record.', 'Error occured', function (r) { });
	       }
	   });
}

function GetCategoryname() {
    debugger;
    $.ajax({
        type: "POST",
        data: "{}",
        url: "BookTypeMaster.aspx/categoryname",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (msg) {
            debugger;
            $("#ddlcategoryname").empty();
            $("#ddlcategoryname").append("<option value='0'>--SELECT--</option>");
            $.each(JSON.parse(msg.d), function (index, obj) {
                $("#ddlcategoryname").append("<option value='" + obj.BookCategoryID + "'>" + obj.Categoryname + "</option>");
            });
        },
        error: function (msg) {
            jAlert('Category Name cannot be added. Try again.', 'Information Message', function (r) {
            });
        }
    });
}

function InsertBooktypemaster() {
    debugger;
    //$("#btnSubmit").click(function () {
    debugger;
    //$("#btnSubmit").attr('disabled', 'disabled');
    
    if ($('#ddlcategoryname').val() == "0") {
        jAlert('Please Select Category Name', 'Information Message', function (r) {
            $('#ddlcategoryname').focus();
        });
        return;
    }
    else if ($("#txtbooktype").val() == "") {
        jAlert('Enter Book Type', 'Information Message', function (r) {
            $("#txtbooktype").focus();
        });
        return;
    }
    else {
        $('#btnsubmit').prop('disabled', 'disabled');
                var ListDetails = [
                //$('#semester option:selected').val(), 
                            $('#ddlcategoryname option:selected').text(),
                            $('#txtbooktype')[0].value,
                            $('#txtdescription')[0].value,
                            $('input[name=radiobutton]:checked').val(),
                            $('#hiddenCode')[0].value
                            ];

        var Data = JSON.stringify({ ilist: ListDetails });
        // Call ajax method to insert data
        // var Data = "{categoryname: '" + $("#ddlcategoryname option:selected").text() + "', + Booktype: '" + $("#txtbooktype").val() + "', Description: '" + $("#txtdescription").val() + "',val:'" + $('input[name=radiobutton]:checked').val() + "'}";

        $.ajax({
            type: "POST",
            data: Data,
            //   data: "{categoryname: '" + $("#ddlcategoryname option:selected").text() + "', + Booktype: '" + $("#txtbooktype").val() + "', Description: '" + $("#txtdescription").val() + "',val:'" + $('input[name=radiobutton]:checked').val() + "'}",
            url: "BookTypeMaster.aspx/insertbookmaster",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "150") {
                    jAlert('Book Type Master Inserted', 'Information Message', function (r) {
                        window.location.href = "BookTypeMaster.aspx";
                        $('#btnsubmit').prop('disabled', null);
                        $('#ddlcategoryname').focus();
                    });
                }
               else if (msg.d == "-150") {
                   jAlert('Book Type Master Updated', 'Information Message', function (r) {
                       window.location.href = "BookTypeMaster.aspx";
                        $('#btnsubmit').prop('disabled', null);
                        $('#ddlcategoryname').focus();
                    });
                }
                else {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            }
        });
    }
}
//});

            // display book
            function UpdateBookmaster() {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{}",
                    // url: "StockTypeMaster.aspx/GetProductTypes",
                    url: "BookTypeMaster.aspx/ShowDataonTable",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#tableUpdation").find("tbody").empty();
                        var data = JSON.parse(msg.d);
                        $.each(data, function (index, obj) {
                            debugger;
                            //var newRowContent = "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.category_id + "</td><td>" + obj.categoryname + "</td><td>" + obj.booktype + "</td><td>" + obj.bookdescription + "</td><td><a href='javascript:void(0);' onclick = Delete('" + JSON.stringify(obj) + "') style='text-decoration: none;'><i class='fa fa-remove' style='color: red;'>Delete</i></a></td><td><a href='javascript:void(0);' onclick = Edit('" + obj.category_id + "') style='text-decoration: none;'><i class='fa fa-remove' style='color: blue;'>Edit</i></a></td></tr>";
                            var newRowContent = "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.categoryname + "</td><td>" + obj.booktype + "</td><td>" + obj.bookdescription + "</td><td><a href='javascript:void(0);' onclick = Edit('" + obj.category_id + "') style='text-decoration: none;color:blue'><i class='fa fa-remove' style='color: blue;'>Edit</i></a></td><td><a href='javascript:void(0);' onclick = PromptAlert('" + obj.category_id + "') style='text-decoration: none;'><i class='fa fa-remove' style='color: red;'>Delete</i></a></td></tr>";
                            $(newRowContent).appendTo($("#tableUpdation"));
                        });
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }
            function Edit(category_id) {
                debugger;
                jConfirm('Edit?', 'Confirm Action', function (r) {
                    if (r) {
                        Edit2(category_id);
                    }
                });
            }

            function Edit2(category_id) {
                debugger;
                $("#rbtexisting").attr("checked", true);
                $("#table1").show();
                $("#tableUpdation").hide();
              //  $("#txtdate").attr("disabled", true);
                $("#btnsubmit").val('Update');
                $('#hiddenCode')[0].value = category_id;
                Edit3(category_id);
            }

            function Edit3(category_id) {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{category_id: '" + category_id + "'}",
                    //  url: "VendorMaster.aspx/EditVendor3",
                    url: "BookTypeMaster.aspx/EditBookmaster",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                         $('#ddlcategoryname').children('option').remove();
                         //append("<option>" + (JSON.parse(msg.d)[0].Appointmentmode) + "</option>").attr("disabled", "disabled");

                        $('#ddlcategoryname').append("<option>" + (JSON.parse(msg.d)[0].categoryname) + "</option>").attr("Selected","Selected");
                        //$('#hiddenCode').val(JSON.parse(msg.d)[0].category_id);
                        $('#txtbooktype').val(JSON.parse(msg.d)[0].booktype);
                        $('#txtdescription').val(JSON.parse(msg.d)[0].bookdescription);
                        //  $("#txtDate").val(JSON.parse(msg.d)[0].Date);
                        //                        $("#txtVendorName").val(JSON.parse(msg.d)[0].Vender_Name);
                        //                        $("#txtAddress").val(JSON.parse(msg.d)[0].Address);
                        //                        $("#txtContactNo").val(JSON.parse(msg.d)[0].Contact);
                        //                        $("#txtEmail").val(JSON.parse(msg.d)[0].Email);
                        //                        $("#txtPurpose").val(JSON.parse(msg.d)[0].Purpose);
                        //                        $("#txtVendorID").val(JSON.parse(msg.d)[0].ID);
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            }



             $("#btnUpdate").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                     url: "BookTypeMaster.aspx/UpdateBookinfo",
                    data: "{categoryname:'" + $("#ddlcategoryname option:selected").value() + "', BookType: '" + $("#txtbooktype").val() + "',Description: '" + $("#txtdescription").val() + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "50") {
                            debugger;
                            jAlert('Book Type Master Updated', 'Information Message', function (r) {
                                btnClear();
                            });
                            return;
                        }
                        else {
                            jAlert('Book Type Master not Updated', 'Information Message', function (r) {
                                btnClear();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Book Type Master not updated', 'Information Message', function (r) {                           
                            btnClear();
                        });
                    }
                });
            });


             


//            function btnClear() {
//                $("#txtProductType")[0].value = "";
//            }

    </script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Library >> Book Type Master </span>--%>
        <%--<div class="header" style="padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
        <%--<tr>
            <td id="g45">
            <a href="BookTypeMaster.aspx" > <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio"
                name="menu" onclick="window.open('BookTypeMaster.aspx','_self');" />&nbsp;&nbsp;BOOK TYPE</a>&nbsp;&nbsp;
           </td>
           <td id="g46" >
            <a href="Booktypefeemaster.aspx"><input type="radio" value="3" id="rbtcomputer" class="inputRadio"  
               name="menu" onclick="window.open('Booktypefeemaster.aspx','_self');" />&nbsp;&nbsp;BOOK FEE</a>
         </td>
          </tr>
          </table>
           </div>--%>
    <div class="header" style="color:White; font-family: Book Antiqua;padding-left:0px; ">
    <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" style="display:none;" checked="checked" name="radiobutton" onclick="OnRadioClick(this);" /><%--&nbsp;&nbsp;UPDATE--%><%--<input
                    type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION--%></center>
    </div>
    <div class="form">
        <table class="  data-table" width="100%" id="table1" align="center" style="font-family: Book Antiqua;  width:100%">
        <tr>
            <td class="col-sm-2" align="right" style="width:35%">
            Category Name &nbsp;&nbsp;<span style="color:red">*</span>
            </td>
            <td colspan="4">
             <select class="form-control input-sm" id="ddlcategoryname" style="width:300px;">
                    <option value="0" selected>SELECT</option>
                </select>
            </td>
        </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width:35%">
                    Book
                    Type&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td colspan="4">
                    <input id="txtbooktype" onKeyPress="return ValidateAlpha(event);" style="width:300px;" class="form-control input-sm" />
                </td>
            </tr>  
             <tr>
                <td class="col-sm-2" align="right" style="width:35%">
                    Description&nbsp;&nbsp;<span style="color:red">*</span>
                </td>
                <td colspan="4">
                    <input id="txtdescription" onKeyPress="return ValidateAlpha(event);" style="width:300px;" class="form-control input-sm" />
                </td>
            </tr>  
            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-info" id="btnsubmit" value="Submit" type="button" onclick="InsertBooktypemaster();" />
                    <%--<input class="btn btn-primary" id="btnSubmit" value="Submit" type="button" />--%>
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
        <%-- <table class="data-table" width="100%" id="table2">             
            <tr>
                <td align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>--%>
        <table id="tableUpdation" class="table table-condensed table-bordered data-table" align="center" style="width:90%;display: none;font-family: Book Antiqua; ">
            
           <thead>
             <tr style="color:Blue;">
                <td align="center" style="width: 1%;">
                    <b>Sr No</b>
                </td>               
               <%-- <td align="center" style="width: 5%;">
                   <b> Book ID</b>
                </td> --%>              
                <td align="left" style="width: 7%;">
                <%--<b>Book Name</b>--%>
                    <b>Category Name</b>
                </td>
                <td align="left" style="width: 7%;">
                <b>Book Type</b>
                </td>
                <td align="left" style="width: 8%;">
                <b>Description</b>
                </td>               
                 <td align="center" style="width: 1%;">
                <b>Update</b>
                </td>
                   <td align="center" style="width: 1%;">
                <b>Delete</b>
                </td>
            </tr></thead>
            <tbody></tbody>

             
             
        </table>
    </div>

</asp:Content>

