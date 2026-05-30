<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BookDestroyed.aspx.cs" Inherits="Reports_BookDestroyed" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {


            $('#ddlcategory').focus();
            $('#trchkdetails1').hide();
            $('#trchkdetails2').hide();
            $('#trchkdetails3').hide();
            $('#trchkdetails4').hide();
            $('#autocompletetable').hide();
            fnGetCategory();
            $('#ddlcategory').bind('change', function () {
                if ($(this).val() != "0") {
                    getAuthor($('#ddlcategory option:selected').val(), 0);
                }
            });
        });



        function OnRadioClick(control) {
            $('#autocompletetable').hide();
            $('#ddlcategory').val("0");
            $('#ddltitle').val("0");
            $('#txtquantity')[0].value = "";
            $('#txtstudent')[0].value = "";
            $('#txtclass')[0].value = "";
            $('#txtrollno')[0].value = "";
            $('#txtremark')[0].value = "";
            $('#txtfine')[0].value = "";
            $('#chkstatus').prop('checked', null);
            if (control.value == 2) {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#ddlcategory').focus();
                $('#table1').hide();
                $('#autocompletetable').show();
                GetExistingdetails("0");
                $('#btnsubmit')[0].value = "Update";

            }
            else {
                $('#table1').show();
                $('#rbtexisting').prop('checked', null);
                $('#rbtnew').prop('checked', 'checked');
                $('#autocompleteTable').hide();
                $('#ddlcategory').focus();
            }
        }





        function clickr() {

            $('#chkstatus').on('change', function () {
                if (this.checked) {
                    $('#trchkdetails1').show();
                    $('#trchkdetails2').show();
                    $('#trchkdetails3').show();
                    $('#trchkdetails4').show();
                }

                else {
                    $('#trchkdetails1').hide();
                    $('#trchkdetails2').hide();
                    $('#trchkdetails3').hide();
                    $('#trchkdetails4').hide();

                }
            });

        }

        function AssignvalueTextBoxes(item) {
            debugger;

            $('#hiddenid')[0].value = item.ID;
            $('#ddlcategory').val(item.Jan);
            getAuthor(item.Jan, 0);

            $('#txtquantity')[0].value = item.Phone;
            if ($('#txtstudent')[0].value == "0" || $('#txtstudent')[0].value == "" || $('#txtstudent')[0].value == "null") {
                $('#chkstatus').attr('checked', null);
                $('#trchkdetails1').hide();
                $('#trchkdetails2').hide();
                $('#trchkdetails3').hide();
                $('#trchkdetails4').hide();
            }
            else {

                $('#chkstatus').attr('checked', 'checked');
                $('#trchkdetails1').show();
                $('#trchkdetails2').show();
                $('#trchkdetails3').show();
                $('#trchkdetails4').show();
            }
            $('#txtstudent')[0].value = item.ReceiptNo;
            $('#txtbookid')[0].value = item.AC;

            $('#txtclass')[0].value = item.Religion;

            $('#txtrollno')[0].value = item.RollNumber;
            $('#txtfine')[0].value = item.RenewAmount;
            $('#txtremark')[0].value = item.Remark1;
            if (item.Jan != "0") {
                getAuthor(item.Jan, item.num);

            }

            batchcode = item.BatchCode;
            //            $('#ddltitle')[0].value = item.Name1;
        }


        function update(srid, BookId) {
            debugger;
            var splitValue = BookId;
            $.ajax
            ({

                type: "POST",
                url: "BookDestroyed.aspx/updaterecords",
                data: "{srd:'" + srid + "',BookId:'" + BookId + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#autocompletetable').hide();

                        AssignvalueTextBoxes(msg.d[0]);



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



        function addTableRow(jQtable, msg) {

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
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Phone;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Remark1;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                var username = '<%= Session["UserName"] %>'
                                debugger;
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

                                        tds += "<a href='#' onclick='update(" + msg.d[z].ID + "," + msg.d[z].num + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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




        function fngetdata() {

            var ListDetails = [
		   $('#ddlcategory option:selected').val(),
		   $('#ddltitle option:selected').val(),
		   $('#txtquantity')[0].value,

		   $('#txtstudent')[0].value,
		   $('#txtclass')[0].value,
		   $('#txtrollno')[0].value,
		   $('#txtfine')[0].value,
		   $('#txtremark')[0].value,
            $('input[name=radiobutton]:checked').val(),
            $('#hiddenid')[0].value,
             $('#txtbookid')[0].value
           ];

            var jsonText = JSON.stringify({ ilist: ListDetails });

            $('#autocompletetable').hide();


            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BookDestroyed.aspx/insertdestroyedbook",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {


                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {




                                case "150":
                                    jAlert('Details not inserted', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtbookname').focus();
                                    });
                                    break;
                                case "100":
                                    jAlert('Book Details saved.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "50":
                                    jAlert('Updated Successfully', 'Information Message', function (r) {
                                        $('#btnsubmit').prop('disabled', null);
                                        $('#txtbookname').focus();
                                    });

                            }
                        }

                    }

                },
                error: function (msg) {
                }
            });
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

        function GetExistingdetails(srid) {
            debugger;

            $.ajax
            ({
                type: "POST",
                url: "BookDestroyed.aspx/updaterecords",
                data: "{srd:'" + srid + "',BookId:'" + 0 + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {



                        if (srid == "0") {
                            deleteRow('autocompletetable');
                            $('#autocompletetable').show();
                            addTableRow('#autocompletetable', msg);
                            $('#autocompletetable').show();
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




        function fnGetCategory() {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetCategoryDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#ddlcategory').get(0).options.length = 0
                        $('#ddlcategory').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddlcategory').get(0).options[$('#ddlcategory').get(0).options.length] = new Option(item.Category, item.ID);
                        });
                    }
                    else {
                        jAlert('Please create category master', 'Information Message', function (r) {
                            $('#ddlcategory').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
            });
        }






        function getAuthor(Author, ID) {
            var abc = "";
            if (Author != "")
                abc = 0;
            $.ajax({
                type: "POST",
                url: "BookDestroyed.aspx/GetBookAuthor",
                data: "{Author:'" + Author + "',BookId:'" + ID + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0 || msg.d[0] != "") {
                        debugger;
                        //                        $('#ddltitle').children('option').remove();
                        //                        $('#ddltitle').get(0).options[0] = new Option("Select", "0");
                        //                        for (var i = 0; i < msg.d.length; i++)
                        //                            $("#ddltitle").append("<option value='" + (msg.d[i].ClassFor) + "'>" + (msg.d[i].ClassFor) + "</option>");
                        //                        $('#ddltitle').val(Author);
                        $('#ddltitle').get(0).options.length = 0
                        $('#ddltitle').get(0).options[0] = new Option("Select", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddltitle').get(0).options[$('#ddltitle').get(0).options.length] = new Option(item.ClassFor, item.num);
                        });
                        $('#ddltitle')[0].value = Author;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }

    </script>
    <input type="hidden" id="hiddenid" enableviewstate="true" />
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <div class="header" style="background-color: #D6E5F5; color: #050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="Label" align="right" style="width: 42%">
                    Book Category&nbsp;&nbsp;
                </td>
                <td style="width: 1055px" class="modal-lg">
                    <select id="ddlcategory" style="width: 150px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td align="left" colspan="2">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 42%">
                    Book Title&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddltitle" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
              <tr>
                <td class="Label" align="right" style="width: 359px">
                   Book ID&nbsp;&nbsp;
                </td>
                <td class="modal-lg" style="width: 1055px">
                    <input id="txtbookid" class="inputText" type="text"  />
                </td>
            </tr>

                <td class="Label" align="right" style="width: 42%">
                    Destroyed By Student&nbsp;&nbsp;
                    <input type="checkbox" style="width: 15px;" id="chkstatus" onclick="clickr();" />
                </td>
                <td>
                </td>
            </tr>
            <tr id="trchkdetails1">
                <td class="Label" align="right" style="width: 42%">
                    Student Code&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudent" style="width: 150px" class="form-control input-sm" type="text" onkeydown="fnNumericvalidation(this);" />
                </td>
            </tr>
            <tr id="trchkdetails2">
                <td class="Label" align="right" style="width: 42%">
                    Class&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtclass" style="width: 150px" class="form-control input-sm" type="text" onKeyPress="return ValidateAlpha(event);" />
                </td>
            </tr>
            <tr id="trchkdetails3">
                <td class="Label" align="right" style="width: 42%">
                    Roll No&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtrollno" style="width: 150px" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" type="text" />
                </td>
            </tr>
            <tr id="trchkdetails4">
                <td class="Label" align="right" style="width: 42%">
                    Fine Amount&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfine" style="width: 150px" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" type="text" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 42%">
                    Destroyed Book Quantity&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtquantity" style="width: 150px" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" type="text" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 42%">
                    Remark&nbsp;&nbsp;
                </td>
                <td>
                    &nbsp;<input id="txtremark" style="width: 150px" class="form-control input-sm"  type="text" />
                </td>
            </tr>
            <tr>
                <td style="width: 42%">
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
    <table id="autocompletetable" class="data-table" style="width: 100%;">
        <tr>
            <td>
                Sr No
            </td>
            <td>
                Book Category
            </td>
            <td>
                Book ID
            </td>
            <td>
                Destroyed Book quantity
            </td>
            <td>
                Remark
            </td>
            <td>
                Update
            </td>
        </tr>
    </table>
</asp:Content>
