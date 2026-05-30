<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Rfid.aspx.cs" Inherits="Rfid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <style>

.glow-on-hover {
    width: 105px;
    height: 35px;
    border: none;
    outline: none;
    color: #fff;
    background: rgba(0, 177, 255, 0.77);
    cursor: pointer;
    position: relative;
    z-index: 0;
    border-radius: 10px;
}

.glow-on-hover:before {
    content: '';
    background: linear-gradient(45deg, #ff0000, #ff7300, #fffb00, #48ff00, #00ffd5, #002bff, #7a00ff, #ff00c8, #ff0000);
    position: absolute;
    top: -2px;
    left:-2px;
    background-size: 400%;
    z-index: -1;
    filter: blur(5px);
    width: calc(100% + 4px);
    height: calc(100% + 4px);
    animation: glowing 20s linear infinite;
    opacity: 0;
    transition: opacity .3s ease-in-out;
    border-radius: 10px;
}

.glow-on-hover:active {
    color: #000
}

.glow-on-hover:active:after {
    background: transparent;
}

.glow-on-hover:hover:before {
    opacity: 1;
}

.glow-on-hover:after {
    z-index: -1;
    content: '';
    position: absolute;
    width: 100%;
    height: 100%;
    background: rgba(0, 177, 255, 0.77);
    left: 0;
    top: 0;
    border-radius: 10px;
}

@keyframes glowing {
    0% { background-position: 0 0; }
    50% { background-position: 400% 0; }
    100% { background-position: 0 0; }
}
</style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            
            $('#Arvind').show();
            $('#autocompleteTable').show();
            var sona = $("#jaanu_my")[0].value;
            debugger;
            $('#txtyear')[0].value = sona;
            $("#btnSubmit").click(function () {
                debugger;
                var sona = $('#txtyear')[0].value;
                if (sona != "") {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Rfid.aspx/InsertupdateCompanyDetails",
                        data: "{Year:'" + sona + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d == "143") {
                                jAlert('Update Successfully', 'Information Message', function (r) {
                                    window.location = "../Home/HomPg.aspx";
                                });
                            }                          
                            else {
                                jAlert('Not Update Acadmic Year For Student RFID', 'Warning Message', function (r) {
                                    $("#Arvind").trigger("click");
                                });
                            }
                        },
                        error: function (msg) {
                            jAlert('Sorry,Technical Issue plz inform administrator.', 'Error Message', function (r) {
                            });
                        }
                    });
                }
                else {
                    jAlert('Acadmic Year cannot be blank', 'Warning Message', function (r) {
                        $("#Arvind").trigger("click");
                    });
                }
            });
        });
                                 
       

    </script>
     <input type="hidden" id="jaanu_my" value="<%= Session["acadmicyear"] %>" />
    <input id="hiddenCode" enableviewstate="true" type="hidden" />
   
    <div class="header" style="color:#20b2aa2e; font-family:Book Antiqua">
     <span style="color:#cd0a0abd; text-align:center"><b>Please Update Lastest Acadmic Year For Student RFID </b></span>  
    </div>   
  

    <table id="autocompleteTable" class="table table-condensed table-bordered data-table" style="width: 100%; display: none; font-family:Book Antiqua">
        <tr>          
            <td class="Label" style="width: 20%; color:Blue; font-weight:bold;" align="center"> 
                <button type="button" class="btn btn-success glow-on-hover" data-toggle="modal" id="Arvind" data-target="#Myheart">(CLICK HERE)</button> 
              </td>         
        </tr>
    </table>
     <!-- Modal -->
    <div class="modal fade" id="Myheart" role="dialog">
        <div class="modal-dialog modal-sm">
            <!-- Modal content-->
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">&times;</button>
                    <h4 class="modal-title"> Student RFID DATE</h4>
                </div>
                <div class="modal-body">
                    <p>
                        Currect Acadmic_year</p>
                    <input type="text" class="form-control input-md" id="txtyear" disabled="disabled"/>
                    <div id="lblupdate" class="text-danger" style="font-weight: bold; text-transform: uppercase;">
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnSubmit" class="btn btn-success" data-dismiss="modal" align="center">Update</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
