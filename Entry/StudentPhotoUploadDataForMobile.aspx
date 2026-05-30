<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StudentPhotoUploadDataForMobile.aspx.cs" Inherits="Entry_StudentPhotoUploadDataForMobile" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Photo Upload (Responsive)</title>

    <!-- Bootstrap 5 CDN -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css"
          rel="stylesheet" />

    <!-- jQuery (WebForms me already ho to dubara mat lagana) -->
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>

    <!-- Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <style>
        body { font-family: "Book Antiqua", serif; }
        .page-header {
            background-color:#D6E5F5;
            color:#050D14;
        }
        .table img {
            width:100px;
            height:100px;
            border:1px solid #000;
            object-fit:cover;
        }
    </style>
</head>
    <body>
  <form id="form1" runat="server" class="container-fluid py-2">

    <input type="hidden" id="HiddenPhoto" />

    <!-- CREATE / VIEW -->
    <div class="row mb-2 page-header py-2">
        <div class="col-12 text-center">
            <input type="radio" value="1" id="rbtnew" checked="checked"
                   name="radiobutton" onclick="OnRadioClick(this);" />
            <label for="rbtnew" class="me-3">CREATE</label>

            <input type="radio" value="2" id="rbtdelelation"
                   name="radiobutton" onclick="OnRadioClick(this);" />
            <label for="rbtdelelation">VIEW</label>
        </div>
    </div>

    <!-- Filters row 1 -->
    <div class="row g-2 mb-2">
        <div class="col-12 col-md-3 text-md-end">
            Section
        </div>
        <div class="col-12 col-md-3">
            <select id="ddlbatch" class="form-select form-select-sm">
                <option value="0">Select</option>
            </select>
        </div>

        <div class="col-12 col-md-3 text-md-end">
            Standard
        </div>
        <div class="col-12 col-md-3">
            <select id="ddlclass" class="form-select form-select-sm">
                <option value="0">Select</option>
            </select>
        </div>
    </div>

    <!-- Filters row 2 -->
    <div class="row g-2 mb-3">
        <div class="col-12 col-md-3 text-md-end">
            Division
        </div>
        <div class="col-12 col-md-3">
            <select id="ddldivision" class="form-select form-select-sm">
                <option>Select</option>
            </select>
        </div>

        <div class="col-12 col-md-3 text-md-end">
            Student Code
        </div>
        <div class="col-12 col-md-3">
            <input id="txtapplicant" value="YYY"
                   class="form-control form-control-sm" />
        </div>
    </div>

    <!-- Buttons -->
    <div class="row mb-3">
        <div class="col-12 text-center">
            <input class="btn btn-primary btn-sm" id="btnsubmit"
                   value="Submit" type="button" onclick="fngetdata();" />
            <input class="btn btn-secondary btn-sm" id="btnclear"
                   value="Clear" type="button" onclick="OnRadioClick(this);" />
            <input class="btn btn-danger btn-sm" id="btnexit"
                   value="Exit" type="button"
                   onclick="window.location='../Home/HomPg.aspx'" />
        </div>
    </div>

    <!-- Students table -->
    <div id="name">
        <div class="table-responsive">
            <table id="autocompleteTable"
                   class="table table-bordered table-striped table-sm align-middle">
                <thead class="table-light">
                <tr>
                    <th style="width:7%; text-align:center;">Sr No</th>
                    <th style="width:10%;">Standard/Division</th>
                    <th style="width:8%;">Roll No</th>
                    <th style="width:25%;">Student Name</th>
                    <th style="width:15%; text-align:center;">Photo Upload</th>
                </tr>
                </thead>
                <tbody>
                <!-- rows JS se addTableRow se aayenge -->
                </tbody>
            </table>
        </div>
    </div>

    <!-- yahan tum apna pura JS (fngetdata, addTableRow, fnImagesave, etc.)
         same copy-paste kar sakte ho, sirf table id / HiddenPhoto same rakho -->

</form>
</body>
</html>
