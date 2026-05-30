<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PTA.aspx.cs" Inherits="Master_NewsAnnouncement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 	
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>  
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            var elementName = $('.pageHead').val();
            $('#pageHead').text(elementName).attr("href", "../MENUS/MasterMenu.aspx");
            $('#subHead').text('News Announcement');
            $('#txtdate')[0].value = fngetDate();

            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {

                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $("#txtEventTime").mask("99:99", { placeholder: 'HH:MM' });
          
            $('#newsupdation').show();
            $('#btnsubmit')[0].value = "Update";
            $('#tableAdd').hide();
            getexistingnews();
        });

        function OnRadioClick(radio) {
            if (radio.value == 1) {
                $('#tableAdd').show();
                $('#newsupdation').hide();
                cleartext();
                $('#btnsubmit')[0].value = "Submit";
                $('#txtdate')[0].value = fngetDate();
                $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            }
            else {
                $('#newsupdation').show();
                $('#tableAdd').hide();
                getexistingnews();
            }
        }
        function addnews() {
            debugger;
           
            var Ischecked = "0";
            if ($('#txtdate')[0].value == "" || $('#txtdate')[0].value == null) {
                jAlert('Please enter date.', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            if ($('#txtEventTime')[0].value == "" || $('#txtEventTime')[0].value == null) {
                jAlert('Please enter time.', 'Information Message', function (r) {
                    $('#txtEventTime').focus();
                });
                return;
            }
            if ($('#txtDesc')[0].value == "" || $('#txtDesc')[0].value == null) {
                jAlert('Please enter Description .', 'Information Message', function (r) {
                    $('#txtDesc').focus();
                });
                return;
            }
            if ($('#chkisselected').is(':checked')) {
                //                var Ischecked = "1";
                var Ischecked = "1";
            }
            else {
                var Ischecked = "1";
            }
            $('#wait').show();
            var ListDetails = [
        $('#txtdate')[0].value,
        $('#txtEventTime')[0].value,
        $('#ddlTimeFormat option:selected').val(),
        $('#txtsubject')[0].value,
        $('#txtDesc')[0].value,
        Ischecked,
        $('input[name=Chknewupdate]:checked').val()
        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "PTA.aspx/insertnews",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#wait').hide();
                    if (msg != null) {
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d == "143")
                                {
                                $('#wait').hide();
                                $('#btnsubmit').prop('disabled', 'disabled');
                                jAlert('Record save successfully', 'Information Message', function (r) {
                                    location.reload("PTA.aspx");
                                });
                            }
                            else if (msg.d == "766") {
                                $('#wait').hide();
                                jAlert('Record Update successfully', 'Information Message', function (r) {
                                    location.reload("PTA.aspx");
                                });
                            }
                            else {
                                jAlert('🚩 No Access 🚩', 'Information Message', function (r) {
                                    window.location.reload();
                                });
                            }
                        }
                    }
                },
                error: function (r) {
                    jAlert('Error Description' + r.d, 'Error Message');
                }
            });
        }
        function cleartext() {
            debugger;
            $('#txtdate')[0].value = "",
        $('#txtEventTime')[0].value = "",
        $('#ddlTimeFormat option:selected').val(),
        $('#txtsubject')[0].value = "",
        $('#txtDesc')[0].value = "",
        $('#chkisselected').attr('checked', false);
        }

        function getexistingnews() {
            debugger;
            $.ajax({
                type: "POST",
                url: "PTA.aspx/getdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg !== "") {
                        if (msg.d != "" && msg.d != null) {
                            $('#newsupdation').find("tr:gt(0)").remove();
                            $.each(msg.d, function (index, item) {
                                if (item.AccountId == "1") {
                                    var status = "Active";
                                }
                                else {
                                    var status = "De-Active";
                                }
                                $('#newsupdation').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + item.Time + "</td><td align='center'>" + item.Subject + "</td><td>" + item.School + "</td><td align='center'><button type='button' class='btn btn-primary' style='width:70px' onclick='updateannouncenews(" + item.ID + ")'>Update</button></td><td align='center'><button type='button' class='btn btn-danger' style='width:70px' onclick='ConfirmDelete(" + item.ID + ")'>Delete</button></td></tr>");
                            });
                        }
                        else {
                            jAlert('Record not found', 'Information Message');
                        }
                    }
                    else {
                        jAlert('Record not found', 'Information Message');
                    }
                },
                error: function (msg) {
                    jAlert('Error Describe', 'Error Message');
                }
            });
        }



        function ConfirmDelete(control) {
            jConfirm("Are you sure you want to delete?", "Warning", function (r) {
                if (r) {
                    fnDelete(control);
                }
            });
        }

        function fnDelete(control) {
            debugger;

            $.ajax({
                type: "POST",
                data: "{ID:" + control + "}",
                url: "PTA.aspx/DeleteMssg",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        jAlert("Record deleted Successfully", "Message", function () {
                            getexistingnews();
                        });
                    }
                    else {
                        jAlert("Error Occured.Please try again", "Message", function () {
                            getexistingnews();
                        });
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured", "Message", function () {
                    });
                }
            });
        }


        function updateannouncenews(code) {
            debugger;
            $('#newsupdation').hide();
            $('#tableAdd').show();
            $('#rbtexisting').attr('checked', 'checked');
            $.ajax({
                type: "POST",
                url: "PTA.aspx/fetchdetails",
                data: "{Id:" + code + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#txtdate')[0].value = msg.d[0].Date;
                        var array = msg.d[0].Time.split(' '),
                        a = array[0], b = array[1];
                        $('#txtEventTime')[0].value = a;
                        $('#ddlTimeFormat')[0].value = b;
                        $('#txtsubject')[0].value = msg.d[0].Subject;
                        $('#txtDesc')[0].value = msg.d[0].School;
                        if (msg.d[0].AccountId == "1") {
                            $('#chkisselected').attr('checked', 'checked');
                        }
                        else {
                            $('#chkisselected').attr('checked', 'checked');
                        }
                        $('#btnsubmit')[0].value = "Update";
                    }
                },
                error: function () {
                    jAlert('Error Description', 'Information Message');
                }
            });
        }
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
    <div style="float: left; margin-top: -8px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >>PTA MEETING  </span>
    <div class="header" style="color:White;padding-left:0px;font-family:Book Antiqua;">
        <center><label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" checked="checked" style="display:none;" onclick="OnRadioClick(this);"
                    name="Chknewupdate" /><%--&nbsp;&nbsp;UPDATE--%></label></center>
    </div>
    <table style="width: 90%; font-family:Book Antiqua" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="input-sm form-control inputText" style="width: 120px;"
                    id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Timing
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
             <table style="width: 40%;">
                    <tr>
                        <td>
                            <input type="text" size="10" id="txtEventTime" style="width: 72px;" class="form-control input-sm" placeholder="HH:MM" />
                        </td>
                        <td>
                            <select id="ddlTimeFormat" style="width: 65px;" class="form-control input-sm">
                                <option id="1">AM</option>
                                <option id="2">PM</option>
                            </select>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
         
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                    Subject
                </td>
                <td colspan="3">
                    <input type="text" style="width: 445px;"  id="txtsubject" />
                </td>
              
            </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Description
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td colspan="3">
                <textarea class="input-sm" style="width: 450px;height: 150px;" rows="3" id="txtDesc"></textarea>
            </td>
            
        </tr>
        <tr style="display:none;">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Active
            </td>
            <td>
                <input type="checkbox" id="chkisselected" name="active"/>
            </td>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4">
                <input class="btn btn-github" id="btnsubmit" value="SUBMIT" type="button" onclick="addnews(this)" />
                <input class="btn btn-danger" id="btnclear" value="CLEAR" type="button" onclick="location.reload();" />
                <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="newsupdation" class="table table-bordered" style="display: none; font-family:Book Antiqua">
        <tr style="color:Blue">
            <td align="center">
                Sr.no
            </td>
            <td align="center">
                Date
            </td>
            <td align="center">
                Time
            </td>
            <td align="center">
                Subject
            </td>
            <td align="center" style="width:200px; height:30px;">
                Description
            </td>
            <td align="center">
           Update
            </td>
            <td align="center">
            Delete
            </td>
        </tr>
    </table>


      <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
    <script type="text/javascript">
        textarea = document.querySelector("#txtDesc");
        textarea.addEventListener('input', autoResize, false);

        function autoResize() {
            this.style.height = 'auto';
            this.style.height = this.scrollHeight + 'px';
        }
    </script>
</asp:Content>
