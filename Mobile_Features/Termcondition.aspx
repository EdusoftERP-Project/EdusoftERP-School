
<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Termcondition.aspx.cs" Inherits="Master_Termcondition"  %>

   

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
 
    <script type="text/javascript" language="javascript">

        $(document).ready(function() {
            
            $('#txtmsg').focus();
            $('#rbtexisting').attr('checked', 'checked');
            $('#rbtnew').prop('checked', null);
            $('#btnsubmit')[0].value = "Update";
            $('#txtmsg').focus();
            fnGetExistingDetails();
         });


        function fninsertBoard() {
            debugger;
            
 
                
            if (!$.trim($("#txtmsg").val())) {
                jAlert('Please enter the message', 'Information Message', function (r) {
                    $('#txtmsg').focus();
                });
                return;
            }



                var ListDetails = [
                $('#txtmsg')[0].value,
                $('input[name=radiobutton]:checked').val()
 
                ];
                var jsonText = JSON.stringify({ ilist: ListDetails });

                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "Termcondition.aspx/InsertupdateBoardDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d == "-2") {
                                        jAlert('This message is already exists.', 'Information Message', function (r) {
                                          
                                            window.location.reload();
                                            $('#txtmsg').focus();
                                        });
                                    }
                                    else {
                                        switch ($('input[name=radiobutton]:checked').val()) {
                                            case "1":
                                                jAlert('Details inserted successfully.', 'Information Message', function (r) {
                                                    window.location.reload();
                                                    $('#txtmsg').focus();
                                                });
                                                break;
                                            case "2":
                                                jAlert('Details updated successfully.', 'Information Message', function (r) {
                                                    window.location.reload();
                                                    $('#txtmsg').focus();
                                                });
                                                break;
                                            default:
                                                jAlert('Details are not updated.', 'Information Message', function (r) {
                                                    $('#txtmsg').focus();
                                                });
                                                break;
                                        }
                                    }
                                }
                                else {
                                    jAlert('Error occured while inserting details', 'Error Message', function (r) {
                                        $('#txtmsg').focus();
                                    });
                                    return;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting details', 'Error Message', function (r) {
                                    $('#txtmsg').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        });
                        return;
                    }
                });
            }


            function OnRadioClick(ratio) {
                debugger;
            $('#table1 input:text,textarea').each(function(index) 
            {
                var textbox = $(this)[0];
                textbox.value = "";
             
            });
  
            if (ratio.value == "2") 
            {
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
            }
            else {
                $('#btnsubmit')[0].value = "Submit";
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
            }

        }

        function fnGetExistingDetails() {
            $.ajax({
                type: "POST",
                url: "Termcondition.aspx/GetDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxes(msg.d[0]);
                    } else if (msg.d == 0 || msg.d == "0" || msg.d <= 0) {
                        jAlert('Record not found.', 'Information Message', function (r) { $('#txtmsg').focus(); });
                    } 
                    
                },
                error: function () {
                    jAlert('Loading Error.', 'Error Message', function (r) { $('#txtmsg').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtmsg')[0].value = item.Code;
         
        }

        function ValidateAlpha(evt)
        {
            var keyCode = (evt.which) ? evt.which : evt.keyCode
            if ((keyCode < 65 || keyCode > 90) && (keyCode < 97 || keyCode > 123) && keyCode != 32)
             
            return false;
                return true;
        }

    </script>
 
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
       Mobile App >>Terms and Conditions</span>
        <div class="header" style="text-align:center !important;padding-left:0px !important;">
    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
        onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE<input type="radio" value="2"
            id="rbtexisting" class="inputRadio" name="radiobutton" style="display:none;" onclick="OnRadioClick(this);fnGetExistingDetails();" /><%--&nbsp;&nbsp;UPDATE--%>
    </div>
       <div class="form">
    <table class="data-table" id="table1">
         <tr>
        <td rowspan="12" style="width: 200px;" align="left">
            <span style="font-size: 18px;">Terms & Conditions&nbsp;<span style="color:red">*</span>
        </td>
    </tr>           
       <tr>
         
            <td>
                <textarea  id="txtmsg" placeholder="Write Something...."  cols="70" rows="10" style="width: 100%;height:336px;" ></textarea>
            </td>
        </tr>  
        <tr>
            
            <td colspan="3" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertBoard();" />
             
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                <input class="button" id="btnexit" value="Exit" type="button" onclick="location.href='../Home/HomPg.aspx'"/>
            </td>
        </tr>
    </table>
    </div>
</asp:Content>