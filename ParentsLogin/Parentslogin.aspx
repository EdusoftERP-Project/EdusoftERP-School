<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
  CodeFile="Parentslogin.aspx.cs" Inherits="ParentsLogin_Parentslogin" %>


  <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- CSS & JS -->
    <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="../bower_components/jquery/jquery.min.js"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js"></script>

    <!-- ❌ duplicate removed -->
    <script src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>

    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" />
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;500;600;700;800&display=swap"
      rel="stylesheet">

    <!-- ParentDashboard.aspx -->

    <style>
      @import url('https://fonts.googleapis.com/css2?family=Poppins:wght@500;700&display=swap');

      .erp-header-unique {
        position: sticky;
        top: 0;
        z-index: 1000;

        background: linear-gradient(110deg, #f3fafe 48%, #e2eaff 80%, #dff3ff 100%);
        border-bottom: 3px solid #1a309766;
        box-shadow: 0 7px 34px #7eb04226;
        font-family: 'Poppins', Arial, sans-serif;
      }

      .erp-header-bar {
        display: flex;
        align-items: center;
        justify-content: space-between;
        max-width: auto;
        margin: 0 auto;
        /*padding: 18px 42px 11px 42px;*/
        background: rgba(255, 255, 255, 0.62);
        border-radius: 0 0 22px 22px;
        box-shadow: 0 12px 36px #368cd644;
        animation: erpHeaderIn 1s cubic-bezier(.21, .89, .56, .98) both;
      }

      @keyframes erpHeaderIn {
        0% {
          opacity: 0;
          transform: translateY(-40px);
        }

        99% {
          opacity: 1;
          transform: translateY(2px);
        }

        100% {
          opacity: 1;
          transform: none;
        }
      }

      .erp-header-logo {
        width: 62px;
        height: 62px;
        border-radius: 50%;
        object-fit: cover;
        box-shadow: 0 3px 16px #1a309766, 0 2px 9px #84def944;
        /*border: 2.7px solid #1a3097;*/
        background: #fff;
        margin-right: 22px;
      }

      .erp-header-details {
        display: flex;
        flex-direction: column;
        align-items: flex-start;
        gap: 0;
      }

      .erp-header-trust {
        font-size: 1.11em;
        color: #385ad0;
        letter-spacing: .1em;
        font-weight: 700;
      }

      .erp-header-title {
        font-size: 1.77em;
        color: #1a3097;
        letter-spacing: .025em;
        font-weight: 800;
        margin-top: -2px;
        margin-bottom: 2px;
      }

      /* center area, user & academic year */
      .erp-header-info {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 7px;
        background: linear-gradient(100deg, #eaf8ff 54%, #bcf1ff 100%);
        border-radius: 19px;
        padding: 10px 32px 10px 19px;
        box-shadow: 0 2px 18px #219fec1c;
        font-size: 1.02em;
        font-weight: 600;
        color: #157de6;
        margin-right: 0px;
        margin-left: 100px;
      }

      .erp-header-info span {
        font-weight: 700;
        color: #21a079;
        letter-spacing: 0.08em;
        background: #eafff7;
        padding: 2.5px 9px;
        border-radius: 7px;
        box-shadow: 0 2px 7px #3af5db47;
      }

      .erp-header-academic {
        display: flex;
        align-items: center;
        gap: 4px;
        margin-top: 2px;
        font-size: 0.99em;
      }

      .erp-header-academic select {
        font-family: 'Poppins', sans-serif;
        font-size: 1em;
        background: #eefaff;
        color: #1a3097;
        border: 1.5px solid #adebe6;
        border-radius: 5px;
        padding: 7px 13px;
        box-shadow: 0 3px 9px #aeecf645;
        transition: border 0.18s;
        cursor: pointer;
      }

      .erp-header-academic select:focus {
        border: 2.5px solid #1a3097;
        outline: none;
      }

      /* right, dashboard actions */
      .erp-header-actions {
        display: flex;
        align-items: center;
        gap: 32px;
      }

      .erp-header-action {
        color: #fff;
        background: linear-gradient(99deg, #1a3097 58%, #21a079 100%);
        font-weight: 600;
        font-size: 1.09em;
        display: flex;
        align-items: center;
        gap: 9px;
        border-radius: 33px;
        padding: 10px 18px 10px 16px;
        box-shadow: 0 3px 18px #1a309745;
        text-decoration: none;
        border: none;
        transition: background 0.19s, box-shadow 0.11s, color 0.11s;
      }

      .erp-header-action img {
        width: 22px;
        height: 22px;
        filter: drop-shadow(0 2px 7px #1a309733);
      }

      .erp-header-action:hover {
        background: linear-gradient(111deg, #21a079 33%, #1a3097 100%);
        color: #eafffc;
        box-shadow: 0 7px 32px #1a309766, 0 2px 7px #21a07922;
      }

      @media (max-width: 950px) {
        .erp-header-bar {
          flex-direction: column;
          align-items: stretch;
          padding: 13px 7vw;
        }

        .erp-header-details {
          align-items: center;
        }

        .erp-header-actions {
          justify-content: center;
        }

        .erp-header-info {
          margin: 24px 2vw;
        }
      }

      body {
        /*background: linear-gradient(120deg, #ede3ff 0%, #90c6ea 100%);*/
        font-family: 'Poppins', 'Segoe UI', Arial, sans-serif;
        margin: 0;
        font-size: 17px;
      }

      /* HEADER */
      .dashboard-header {
        display: flex;
        align-items: center;
        justify-content: space-between;
        background: linear-gradient(86deg, #f3f9ff 74%, #d4f2ff 100%);
        border-bottom: 3px solid #5381db;
        box-shadow: 0 7px 24px #a9b5d626;
        padding: 20px 34px 12px 26px;
      }

      /* LOGO BLOCK */
      .dashboard-header-logo img {
        width: 60px;
        height: 60px;
        border-radius: 50%;
        box-shadow: 0 2px 12px #4281ea38;
        background: #fff;
        border: 2.8px solid #5b53d6;
      }

      /* PAGE TITLE */
      .dashboard-header-title {
        font-size: 2.1em;
        font-weight: 800;
        color: #323c6f;
        letter-spacing: .04em;
        margin-left: 10px;
      }

      /* USER PANEL */
      .dashboard-header-info {
        background: #e8feee;
        padding: 14px 28px;
        border-radius: 18px;
        box-shadow: 0 7px 18px #21a07918;
        display: flex;
        flex-direction: column;
        align-items: flex-start;
        gap: 7px;
        margin-left: auto;
        margin-right: 34px;
      }

      .dashboard-header-info span {
        font-weight: 700;
        color: #2e9e4e;
        background: #d2f5e0;
        padding: 4px 14px;
        border-radius: 6px;
      }

      .dashboard-header-controls {
        display: flex;
        gap: 22px;
      }

      .dashboard-header-button {
        background: linear-gradient(90deg, #3176e7 60%, #19c46a 100%);
        color: #fff;
        border-radius: 22px;
        padding: 10px 26px;
        font-weight: 600;
        text-shadow: 0 2px 12px #3177a788;
        display: flex;
        align-items: center;
        gap: 7px;
        border: none;
        box-shadow: 0 8px 18px #3176e736;
        font-size: 1.08em;
        cursor: pointer;
        transition: background 0.18s, box-shadow 0.18s;
      }

      .dashboard-header-button:hover {
        background: linear-gradient(90deg, #19c46a 49%, #3176e7 100%);
        box-shadow: 0 15px 30px #19c46a28;
      }

      /* MAIN DASHBOARD GRID */
      .dashboard-main {
        max-width: 1260px;
        margin: 0 auto;
        padding: 54px 30px 34px 30px;
        display: grid;
        grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
        gap: 48px;
      }

      /* CARD DESIGN */
      .dashboard-card {
        background: linear-gradient(104deg, #f5edfd 70%, #e3eeff 100%);
        border-radius: 38px;
        box-shadow: 0 18px 38px #3176e722, 0 2px 12px #3176e744;
        padding: 34px 14px 32px 14px;
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: 19px;
        min-height: 210px;
        cursor: pointer;
        transition: box-shadow 0.22s, transform 0.16s;
      }

      .dashboard-card:hover {
        box-shadow: 0 44px 90px #19c46a1a, 0 8px 38px #3176e769;
        transform: scale(1.06) translateY(-8px);
      }

      .dashboard-card img {
        width: 75px;
        height: 75px;
        object-fit: contain;
        border-radius: 14px;
        box-shadow: 0 7px 28px #53a9e833;
        margin-bottom: 12px;
        background: #fff;
      }

      .dashboard-card-title {
        font-size: 1.15em;
        font-weight: 600;
        color: #323c6f;
        text-align: center;
        letter-spacing: .02em;
      }

      @media (max-width: 900px) {
        .dashboard-main {
          grid-template-columns: repeat(auto-fit, minmax(170px, 1fr));
          gap: 22px;
          padding: 27px 6vw 15px 6vw;
        }

        .dashboard-header-info {
          margin-right: 0;
          align-items: center;
          padding: 8px 13px;
        }

        .dashboard-card {
          min-height: 130px;
          padding: 19px 6px 15px 6px;
        }

        .dashboard-card img {
          width: 55px;
          height: 55px;
        }
      }

      /* User Box Style in Header */
      .erp-header-userbox {
        display: flex;
        align-items: center;
        background: #17486b;
        border-radius: 3px 0 0 3px;
        padding: 6px 14px 6px 22px;
        font-weight: bold;
        font-size: 1.28em;
        color: #fff;
        text-shadow: 0 2px 9px #213d6c32, 0 1px 1px #14204693;
        letter-spacing: 0.02em;
        min-width: 120px;
      }

      .erp-header-usericonbox {
        background: #fcce5b;
        border-radius: 0 6px 6px 0;
        padding: 2px 14px 2px 8px;
        margin-left: -3px;
        display: flex;
        align-items: center;
        border: 2px solid #e3d3a4;
        height: 54px;
      }

      .erp-header-usericonbox img,
      .erp-header-usericonbox svg {
        width: 44px;
        height: 44px;
        border-radius: 50%;
        background: #fff6cc;
        box-shadow: 0 4px 12px #b8891c55;
      }

      /* Optional: Down arrow for dropdown */
      .erp-header-usericonbox .fa-chevron-down,
      .erp-header-usericonbox .dropdown-arrow {
        margin-left: 7px;
        color: #a78416;
        font-size: 1.23em;
        vertical-align: middle;
      }

      /* Responsive */
      @media (max-width: 700px) {
        .erp-header-userbox {
          font-size: 1em;
          min-width: 90px;
        }

        .erp-header-usericonbox {
          height: 36px;
        }

        .erp-header-usericonbox img {
          width: 28px;
          height: 28px;
        }
      }

      .erp-header-actions {
        display: flex;
        align-items: center;
        gap: 0px;
      }

      .erp-header-adminblock {
        display: flex;
        align-items: center;
        margin-right: 22px;
        box-sizing: border-box;
      }

      .erp-header-adminname {
        background: #17486b;
        border-radius: 3px 0 0 3px;
        height: 54px;
        min-width: 100px;
        padding: 6px 18px 6px 20px;
        display: flex;
        align-items: center;
        font-size: 1.28em;
        font-weight: bold;
        color: #fff;
        letter-spacing: 0.04em;
        text-shadow: 0 2px 7px #1a309732, 0 1px 2px #14204683;
      }

      .erp-header-adminicon {
        background: #fcce5b;
        border-radius: 0 6px 6px 0;
        height: 54px;
        display: flex;
        align-items: center;
        border: 2px solid #e3d3a4;
        padding: 0 16px 0 7px;
        margin-left: -4px;
        box-shadow: 0 2px 7px #ca952e1e;
        position: relative;
        cursor: pointer;
      }

      .erp-header-adminicon img {
        width: 44px;
        height: 44px;
        border-radius: 50%;
        background: #fff6cc;
        box-shadow: 0 3px 14px #b8891c44;
      }

      .erp-arrow {
        margin-left: 6px;
        font-size: 1.27em;
        color: #a78416;
        vertical-align: middle;
        pointer-events: none;
      }

      .erp-dropdown-menu {
        display: none;
        position: absolute;
        top: 54px;
        right: 6px;
        min-width: 145px;
        background: #ffffff;
        box-shadow: 0 6px 18px #5e67ae88;
        border-radius: 0 0 9px 9px;
        overflow: hidden;
        z-index: 25;
      }

      .erp-dropdown-link {
        display: block;
        padding: 14px 22px;
        color: #225;
        font-size: 1.07em;
        text-decoration: none;
        font-weight: 500;
        transition: background 0.14s, color 0.14s;
        border-bottom: 1px solid #e5eaf2;
      }

      .erp-dropdown-link:last-child {
        border-bottom: none;
      }

      .erp-dropdown-link:hover {
        background: #e6f5ff;
        color: #1a3097;
      }

      /* Show dropdown on click */
      .erp-header-adminicon.active .erp-dropdown-menu {
        display: block;
      }

      /* Responsive (optional) */
      @media (max-width: 800px) {
        .erp-header-adminblock {
          margin-right: 2vw;
        }

        .erp-header-adminname,
        .erp-header-adminicon {
          height: 40px;
        }

        .erp-header-adminicon img {
          width: 28px;
          height: 28px;
        }
      }

      /* Optional: pointer on dropdown trigger */
      .erp-header-adminicon:hover,
      .erp-header-adminicon:active {
        box-shadow: 0 6px 32px #b8891c44;
      }

      .erp-header-actions {
        display: flex;
        align-items: center;
        gap: 0px;
      }

      .erp-header-adminblock {
        display: flex;
        align-items: center;
        margin-right: 22px;
        box-sizing: border-box;
      }

      .erp-header-adminname {
        background: #17486b;
        border-radius: 3px 0 0 3px;
        height: 54px;
        min-width: 100px;
        padding: 6px 18px 6px 20px;
        display: flex;
        align-items: center;
        font-size: 1.28em;
        font-weight: bold;
        color: #fff;
        letter-spacing: 0.04em;
        text-shadow: 0 2px 7px #1a309732, 0 1px 2px #14204683;
      }

      .erp-header-adminicon {
        background: #fcce5b;
        border-radius: 0 6px 6px 0;
        height: 54px;
        display: flex;
        align-items: center;
        border: 2px solid #e3d3a4;
        padding: 0 16px 0 7px;
        margin-left: -4px;
        box-shadow: 0 2px 7px #ca952e1e;
        position: relative;
        cursor: pointer;
      }

      .erp-header-adminicon img {
        width: 44px;
        height: 44px;
        border-radius: 50%;
        background: #fff6cc;
        box-shadow: 0 3px 14px #b8891c44;
      }

      .erp-arrow {
        margin-left: 6px;
        font-size: 1.27em;
        color: #a78416;
        vertical-align: middle;
        pointer-events: none;
      }

      /* Dropdown menu hidden by default */
      .erp-dropdown-menu {
        display: none;
        position: absolute;
        top: 54px;
        right: 6px;
        min-width: 155px;
        background: #fff;
        box-shadow: 0 6px 22px #3b426a40;
        border-radius: 0 0 11px 11px;
        overflow: hidden;
        z-index: 200;
      }

      .erp-dropdown-link {
        display: block;
        padding: 14px 22px;
        color: #1a3097;
        font-size: 1.07em;
        text-decoration: none;
        font-weight: 600;
        transition: background 0.14s, color 0.14s;
        border-bottom: 1px solid #e5eaf2;
      }

      .erp-dropdown-link:last-child {
        border-bottom: none;
      }

      .erp-dropdown-link:hover {
        background: #e6f5ff;
        color: #1a3097;
      }

      /* Show dropdown when active */
      .erp-header-adminicon.active .erp-dropdown-menu {
        display: block;
      }

      /* Optional: pointer on dropdown trigger */
      .erp-header-adminicon:hover,
      .erp-header-adminicon:active {
        box-shadow: 0 6px 32px #b8891c44;
      }

      /* Responsive */
      @media (max-width: 800px) {
        .erp-header-adminblock {
          margin-right: 2vw;
        }

        .erp-header-adminname,
        .erp-header-adminicon {
          height: 40px;
        }

        .erp-header-adminicon img {
          width: 28px;
          height: 28px;
        }
      }

      .dash-header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        background: #fff;
        padding: 13px 20px;
        border-radius: 12px;
        box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
      }

      .dash-header-left {
        display: flex;
        align-items: center;
      }

      .dash-avatar img {
        width: 55px;
        height: 55px;
        border-radius: 50%;
      }

      .dash-welcome {
        /*margin-left: 15px;*/
      }

      .dash-welcome h2 {
        margin: 0;
        font-size: 23px;
      }

      .dash-welcome-sub {
        font-size: 13px;
        color: #666;
      }

      .dash-header-right {
        display: flex;
        align-items: center;
        gap: 10px;
      }

      .dash-academic select {
        padding: 5px;
        border-radius: 6px;
      }

      /* --- PROFESSIONAL FEES CHART DESIGN --- */
      .fees-chart-card {
        background: #f5f8fc;
        padding: 16px 16px 20px 16px;
        /* tight padding for uniform grid height */
        border-radius: 12px;
        box-shadow: 0 4px 15px rgba(0, 0, 0, 0.05);
        border: 1px solid #e2e8f0;
        position: relative;
        font-family: inherit;
        /* No overflow: hidden; so it doesn't accidentally chop absolute labels */
      }

      .fees-chart-title {
        font-size: 1.7rem;
        font-weight: 600;
        color: #1e293b;
        margin: 0 0 10px 0 !important;
        display: block !important;
        border-bottom: 1px solid #f1f5f9;
        padding-bottom: 8px;
        text-align: center;
        line-height: 1.4;
      }

      .chart-container {
        display: flex !important;
        flex-direction: row !important;
        align-items: flex-end !important;
        justify-content: space-between !important;
        position: relative !important;
        width: 100% !important;
        height: 130px !important;
        box-sizing: border-box !important;
        margin: 0 !important;
        padding: 0 !important;
        /* border-bottom: 1px solid #cbd5e1 !important;*/
        /* The new bottom bounding line */
      }

      .chart-y-axis {
        display: flex !important;
        flex-direction: column !important;
        justify-content: space-between !important;
        height: 130px !important;
        font-size: 1.99rem;
        font-weight: 500;
        color: #64748b;
        padding: 0 6px 28px 0 !important;
        flex-shrink: 0 !important;
        border-right: 1px solid #cbd5e1 !important;
        position: static !important;
        margin: 0 !important;
        width: 30px !important;
        min-width: 30px !important;
        box-sizing: border-box !important;
      }

      .chart-y-label {
        position: relative;
        text-align: right;
        display: block;
        line-height: 1;
        white-space: nowrap;
      }

      .chart-bars {
        display: flex !important;
        align-items: flex-end !important;
        justify-content: space-evenly !important;
        flex-grow: 1 !important;
        height: 130px !important;
        padding-bottom: 0 !important;
        position: relative !important;
        box-sizing: border-box !important;
        margin: 0 !important;
      }

      /* Horizontal gridlines */
      .chart-bars::before {
        content: '';
        position: absolute;
        bottom: 28px;
        left: 0;
        right: 0;
        /* Align baseline completely dynamically */
        border-bottom: 1px solid #cbd5e1;
        /* The upper bounding line (baseline) */
      }

      .chart-bars::after {
        content: '';
        position: absolute;
        bottom: 78px;
        left: 0;
        right: 0;
        border-bottom: 1px dashed #f1f5f9;
        z-index: 0;
      }

      .chart-bar-group {
        display: flex !important;
        flex-direction: column !important;
        align-items: center !important;
        justify-content: flex-end !important;
        width: 30% !important;
        height: 100% !important;
        position: relative !important;
        z-index: 1 !important;
        margin: 0 !important;
        box-sizing: border-box !important;
      }

      .chart-bar {
        width: clamp(32px, 5vw, 44px) !important;
        border-radius: 6px 6px 0 0 !important;
        position: relative !important;
        display: flex !important;
        align-items: flex-start !important;
        /* text at the top inside */
        justify-content: center !important;
        color: #ffffff !important;
        font-size: 0.9rem !important;
        font-weight: 600 !important;
        padding-top: 6px !important;
        padding-bottom: 0 !important;
        cursor: pointer;
        transition: opacity 0.2s ease, transform 0.2s ease;
        animation: growUp 1s ease-out forwards;
        transform-origin: bottom;
        box-sizing: border-box !important;
      }

      .chart-bar:hover {
        opacity: 0.85;
      }

      @keyframes growUp {
        from {
          transform: scaleY(0);
        }

        to {
          transform: scaleY(1);
        }
      }

      .chart-bar.academic {
        background-color: #3b82f6 !important;
      }

      .chart-bar.paid {
        background-color: #10b981 !important;
      }

      .chart-bar.pending {
        background-color: #ef4444 !important;
      }

      .chart-bar-label {
        position: static !important;
        /* Text naturally takes up robust space inside the div */
        display: flex !important;
        align-items: center !important;
        justify-content: center !important;
        height: 28px !important;
        font-size: 1.6rem !important;
        font-weight: 500 !important;
        color: #475569 !important;
        text-align: center !important;
        width: 100% !important;
        line-height: 1 !important;
        margin: 0 !important;
      }

      @media (max-width: 650px) {
        .fees-chart-card {
          padding: 14px !important;
        }

        .chart-y-axis {
          width: 45px !important;
          min-width: 45px !important;
          padding-right: 6px !important;
          font-size: 0.65rem !important;
        }

        .chart-bar {
          width: clamp(24px, 4vw, 32px) !important;
          font-size: 0.6rem !important;
        }

        .chart-bar-label {
          font-size: 0.65rem !important;
        }
      }

      .dash-summary {
        display: grid;
        grid-template-columns: minmax(130px, 0.7fr) 2.2fr 1fr minmax(180px, 1.15fr);
        gap: 14px;
        padding: 0 10px;
        margin-bottom: 13px;
        align-items: stretch;
      }

      @media (max-width: 1200px) {
        .dash-summary {
          grid-template-columns: minmax(120px, 0.6fr) 2fr 0.9fr minmax(160px, 1fr);
        }
      }

      @media (max-width: 1000px) {
        .dash-summary {
          grid-template-columns: 1fr 1fr;
        }
      }

      @media (max-width: 600px) {
        .dash-summary {
          grid-template-columns: 1fr;
        }
      }

      /* --- PROFESSIONAL FEES CHART DESIGN END --- */
      /* --- ATTENDANCE MONTH-WISE STYLES --- */
      .att-card {
        max-height: 220px;
        display: flex;
        flex-direction: column;
      }

      .att-header {
        margin-bottom: 12px !important;
        flex-shrink: 0;
        text-align: center;
      }

      .att-monthly-list {
        display: grid;
        grid-template-columns: 1fr 1fr;
        column-gap: 15px;
        row-gap: 0px;
        overflow-y: auto;
        flex-grow: 1;
        padding-right: 5px;
      }

      .att-monthly-list::-webkit-scrollbar {
        width: 4px;
      }

      .att-monthly-list::-webkit-scrollbar-track {
        background: #f1f5f9;
      }

      .att-monthly-list::-webkit-scrollbar-thumb {
        background: #cbd5e1;
        border-radius: 10px;
      }

      .att-monthly-row {
        display: flex;
        align-items: center;
        gap: 8px;
        margin-bottom: 10px;
        font-size: 0.8rem;
      }

      .month-lbl {
        /*min-width: 42px;*/
        font-weight: 600;
        color: #334155;
        text-transform: uppercase;
      }

      .month-bar-wrap {
        flex: 1;
        height: 10px;
        background: #e2e8f0;
        border-radius: 10px;
        overflow: hidden;
        display: flex;
      }

      .month-bar-fill {
        height: 100%;
        transition: width 0.5s ease;
        display: flex;
        align-items: center;
        justify-content: center;
        color: #fff;
        font-size: 0.68rem;
        font-weight: 800;
        overflow: hidden;
        white-space: nowrap;
      }

      .month-bar-fill.present {
        background: #4caf50;
      }

      .month-bar-fill.absent {
        background: #c3d0e3;
      }

      .month-pct {
        min-width: 40px;
        text-align: right;
        font-weight: 700;
        color: #1e293b;
        font-size: 0.75rem;
      }

      .month-present {
        min-width: 19px;
        text-align: right;
        font-weight: 700;
        color: #4caf50;
        font-size: 1rem;
      }

      .month-absent {
        min-width: 19px;
        text-align: right;
        font-weight: 700;
        color: #c3d0e3;
        font-size: 1rem;
      }
    </style>



    <script type="text/javascript" language="javascript">
      debugger;
      var studcode = '<%=Session["UserName"]%>'
      var AcadmicCode = '<%= Session["Year"] %>';
      var ReceiptNo = '<%= Session["Year"] %>';
      debugger;
      var popup = '<%=Session["AA"]%>'
      if (popup != 1) {
        jAlert('No Internet Connection,Please Connect Internet then try again ', 'Warning', function (r) { window.location = "../frmlogin.aspx"; });
      }
      function getsnewdetails(studcode) {
        window.open('Personaldetailsnew.aspx?StudentCode=' + studcode, "_self");
      }
      function getFeeDetails() {
        window.location.replace('Paidfeenewdetails.aspx');
      }
      function pendingfeesdetails() {
        window.location.replace('Pendingfeedetails.aspx');
      }
      function Studentattendance() {
        window.location.replace('StudentAttendanceReport.aspx');
      }
      function busdetails() {
        window.location.replace('busdetails.aspx');
      }
      function examresult() {
        window.location.replace('Result.aspx');
      }
      function examtimetable() {
        window.location.replace('Examtimetable.aspx');
      }
      function contact() {
        window.location.replace('Contacttoschool.aspx');
      }
      function newannouncement() {
        window.location.replace('video.aspx');
      }
      function feedback() {
        window.location.replace('Feedbackpage.aspx');
      }
      function classtimetable() {
        window.location.replace('Classtimetabledetails.aspx');
      }
      function Holiday() {
        window.location.replace('holidaylistforparent.aspx');
      }
      function Notes() {
        debugger;
        window.location.replace("Notes.aspx");
      }
      function PTA() {
        window.location.replace("PTA.aspx");
      }
      function MyMSGP() {
        window.location.replace("enquiryregistration.aspx");
      }
      function NewsAnnouncement() {
        window.location.replace("NewsAnnouncement.aspx");
      }
      function MyNotice() {
        window.location.replace("MyNotice.aspx");
      }
      function librarydetails() {
        debugger;
        window.location.replace("Librarydetails.aspx");
      }
      function Notes() {
        debugger;
        window.location.replace("Notes.aspx");
      }
      function Photo() {
        document.getElementById('idCardModal').classList.add('active');
        $('#idStudentName').text('LOADING...');

        $.ajax({
          type: "POST",
          url: "Parentslogin.aspx/GetIDCardDetails",
          data: "{}",
          contentType: "application/json; charset=utf-8",
          dataType: "json",
          success: function (response) {
            if (response.d) {
              if (response.d.Error) {
                $('#idStudentName').text('ERROR LOADING DATA');
              } else {
                $('#idStudentName').text(response.d.Name);
                $('#idStudentPhoto').attr('src', response.d.Photo);
                $('#idStudentCode').text(response.d.StudentCode);
                $('#idRollNo').text(response.d.RollNo);
                $('#idSection').text(response.d.Section);
                $('#idStandard').text(response.d.Standard);
                $('#idAcadYear').text(response.d.AcademicYear);
                $('#idBarcodeImg').attr('src', 'https://barcode.tec-it.com/barcode.ashx?data=' + response.d.StudentCode + '&code=Code128&hidehrt=1');
                $('#idSchoolName').text(response.d.SchoolName);
                $('#idSchoolAddress').html((response.d.SchoolAddress || '').replace(/\n/g, '<br/>'));
              }
            }
          },
          error: function () {
            $('#idStudentName').text('CONNECTION ERROR');
          }
        });
      }
      function closeIDCard() {
        document.getElementById('idCardModal').classList.remove('active');
      }
      function video() {
        debugger;
        window.location.replace("video.aspx");
      }
      function Homeworkspage() {
        debugger;
        window.location.replace("Homeworklist.aspx");
      }
      function NewsCirculars() {
        debugger;
        window.location.replace("NewsCirculars.aspx");
      }
      function MyRequestform() {
        debugger;
        window.location.replace("RequestFormforstudent.aspx");
      }
      function mymoti() {
        debugger;
        window.location.replace("SuggestionFormforstudent.aspx");
      }
      function SAssment() {
        debugger;
        window.location.replace("SAssment.aspx");
      }
      $(document).ready(function () {
        GetInOutTime();
        GetFeedetails();
        GetMonthlyAttendance();
      });
      function GetInOutTime() {
        $.ajax({
          type: "POST",
          url: "Parentslogin.aspx/GetInOutTime",
          data: JSON.stringify({ studId: '<%= Session["StudentCode"] %>' }),
          contentType: "application/json; charset=utf-8",
          dataType: "json",
          success: function (response) {
            $('#inTime').text(response.d.InTime);
            $('#outTime').text(response.d.OutTime);
          },
          error: function () {
            $('#inTime').text("Error");
            $('#outTime').text("Error");
          }
        });
      }
      function GetFeedetails() {
        $.ajax({
          type: "POST",
          url: "Parentslogin.aspx/GetFeedetails",
          data: JSON.stringify({
            studId: '<%= Session["StudentCode"] %>',
            Year: '<%= Session["Year"] %>'
          }),
          contentType: "application/json; charset=utf-8",
          dataType: "json",
          success: function (response) {

            let paid = parseFloat(response.d.PaidFees.replace(/,/g, '')) || 0;
            let pending = parseFloat(response.d.PendingFees.replace(/,/g, '')) || 0;
            let total = parseFloat(response.d.AcademicFees.replace(/,/g, '')) || 0;

            // Text update
            $('#PAIDFEES').html("&#8377; " + response.d.PaidFees);
            $('#PENDINGFEES').html("&#8377; " + response.d.PendingFees);

            // Chart scale
            let max = Math.max(total, paid, pending);
            let step = Math.ceil(max / 5 / 5000) * 5000;
            let top = step * 5;

            $('.chart-y-label').each(function (i) {
              let val = (5 - i) * step / 1000;
              $(this).html(val === 0 ? "&#8377;0" : "&#8377;" + val + "K");
            });

            function getHeight(val) {
              let h = (val / top) * 100;
              return Math.max(h, 10);
            }

            // Set heights
            $('#academicBar')
              .css('height', getHeight(total) + 'px')
              .html("&#8377;" + response.d.AcademicFees);

            $('#paidBar')
              .css('height', getHeight(paid) + 'px')
              .html("&#8377;" + response.d.PaidFees);

            $('#pendingBar')
              .css('height', getHeight(pending) + 'px')
              .html("&#8377;" + response.d.PendingFees);
          },
          error: function () {
            $('#PAIDFEES').text("Error");
            $('#PENDINGFEES').text("Error");
          }
        });
      }

      function GetMonthlyAttendance() {
        $.ajax({
          type: "POST",
          url: "Parentslogin.aspx/GetMonthlyAttendance",
          data: "{}",
          contentType: "application/json; charset=utf-8",
          dataType: "json",
          success: function (response) {
            if (response.d) {
              var html = '';
              for (var i = 0; i < response.d.length; i++) {
                var m = response.d[i];
                html += '<div class="att-monthly-row">';
                html += '<span class="month-lbl">' + m.MonthName + '</span>';
                html += '<div class="month-bar-wrap">';
                html += '  <div class="month-bar-fill present" style="width: ' + m.Percentage + '%" title="Present: ' + m.Percentage + '%">' + (m.Percentage >= 20 ? m.Percentage + '%' : '') + '</div>';
                html += '  <div class="month-bar-fill absent" style="width: ' + m.AbsentPercentage + '%" title="Absent: ' + m.AbsentPercentage + '%">' + (m.AbsentPercentage >= 20 ? m.AbsentPercentage + '%' : '') + '</div>';
                html += '</div>';
                html += '<span class="month-present">P: ' + m.Present + '</span>';
                html += '<span class="month-absent">A: ' + m.Absent + '</span>';
                html += '</div>';
              }
              $('#attMonthlyList').html(html);
            }
          }
        });
      }
    </script>
    <form>
      <div class="main-wrapper">



        <!-- ===== SUMMARY ROW ===== -->
        <div class="dash-summary">
          <!-- IN/OUT TIME -->
          <div class="time-col">
            <div class="time-card">
              <div class="time-arrow"><i class="fa-solid fa-arrow-right"></i></div>
              <div class="time-info">
                <div class="time-label">IN TIME</div>
                <div class="time-val" id="inTime">--:-- --</div>
              </div>
              <span class="time-check"><i class="fa-solid fa-check-circle"></i></span>
            </div>
            <div class="time-card">
              <div class="time-arrow"><i class="fa-solid fa-arrow-left"></i></div>
              <div class="time-info">
                <div class="time-label">OUT TIME</div>
                <div class="time-val" id="outTime">--:-- --</div>
              </div>
              <span class="time-check"><i class="fa-solid fa-check-circle"></i></span>
            </div>
          </div>

          <!-- ATTENDANCE SUMMARY -->
          <div class="att-card">
            <div class="att-header">Attendance Summary</div>
            <div id="attMonthlyList" class="att-monthly-list">
              <!-- Rows loaded dynamically -->
              <div style="text-align:center; color:#999; font-size:0.8rem; margin-top:20px;">Loading month-wise data...
              </div>
            </div>
          </div>

          <!-- FEES CHART -->
          <div class="fees-chart-card">
            <div class="fees-chart-title">Fees Summary</div>
            <div class="chart-container">
              <div class="chart-y-axis">
                <span class="chart-y-label">&#8377;25K</span>
                <span class="chart-y-label">&#8377;20K</span>
                <span class="chart-y-label">&#8377;15K</span>
                <span class="chart-y-label">&#8377;10K</span>
                <span class="chart-y-label">&#8377;5K</span>
                <span class="chart-y-label">&#8377;0</span>
              </div>
              <div class="chart-bars">
                <div class="chart-bar-group">
                  <div id="academicBar" class="chart-bar academic"></div>
                  <div class="chart-bar-label">Academic</div>
                </div>

                <div class="chart-bar-group">
                  <div id="paidBar" class="chart-bar paid"></div>
                  <div class="chart-bar-label">Paid</div>
                </div>

                <div class="chart-bar-group">
                  <div id="pendingBar" class="chart-bar pending"></div>
                  <div class="chart-bar-label">Pending</div>
                </div>
              </div>
            </div>
          </div>

          <!-- FEES AMOUNT -->
          <div class="fees-amt-col">
            <div class="fee-item">
              <div class="fee-icon blue-bg"><i class="fa-solid fa-file-invoice-dollar"></i></div>
              <div class="fee-detail">
                <div class="fee-label">PAID FEES</div>
                <div class="fee-val" id="PAIDFEES">&#8377;0</div>
              </div>
              <span class="fee-check"><i class="fa-solid fa-check-circle"></i></span>
            </div>
            <div class="fee-item">
              <div class="fee-icon gray-bg"><i class="fa-solid fa-file-invoice-dollar" style="color:#aaa;"></i></div>
              <div class="fee-detail">
                <div class="fee-label">PENDING FEES</div>
                <div class="fee-val" id="PENDINGFEES">&#8377;0</div>
              </div>
              <span class="fee-check" style="color:#aaa;"><i class="fa-solid fa-clock"></i></span>
            </div>
          </div>
        </div>

        <!-- CARDS GRID -->
        <div class="cards-section">
          <div class="cards-grid">

            <!-- Row 1 -->
            <div class="d-card" onclick="getsnewdetails(studcode)">
              <img src="../Images/admissionregister.png" class="d-card-icon" />
              <div class="d-card-label">&#128100; Profile</div>
            </div>

            <div class="d-card" onclick="getFeeDetails()">
              <img src="../Images/paid.png" class="d-card-icon" />
              <div class="d-card-label">&#128176; Fees</div>
            </div>

            <div class="d-card" onclick="pendingfeesdetails()">
              <img src="../Images/pendingfees.png" class="d-card-icon" />
              <div class="d-card-label">&#128209; Pending Fees</div>
            </div>

            <div class="d-card" onclick="MyNotice()">
              <img src="../Images/noticereport.png" class="d-card-icon" />
              <div class="d-card-label">&#128226; Notice</div>
            </div>

            <div class="d-card" onclick="Holiday()">
              <img src="../Images/studentholiday.png" class="d-card-icon" />
              <div class="d-card-label">&#127881; Holidays &amp; Events</div>
            </div>

            <div class="d-card" onclick="Studentattendance()">
              <img src="../Images/studentatt.png" class="d-card-icon" />
              <div class="d-card-label">&#10003; Attendance</div>
            </div>

            <div class="d-card" onclick="classtimetable()">
              <img src="../Images/studenttimetable.png" class="d-card-icon" />
              <div class="d-card-label">&#128197; Class Schedule</div>
            </div>

            <!-- Row 2 -->
            <div class="d-card" onclick="NewsAnnouncement()">
              <img src="../Images/announcement.png" class="d-card-icon" />
              <div class="d-card-label">&#128227; Announcement</div>
            </div>

            <div class="d-card" onclick="Notes()">
              <img src="../Images/note.png" class="d-card-icon" />
              <div class="d-card-label">&#128218; Teaching Updates</div>
            </div>

            <div class="d-card" onclick="Homeworkspage()">
              <img src="../Images/studenthomework.png" class="d-card-icon" />
              <div class="d-card-label">&#128221; Homework</div>
            </div>

            <div class="d-card" onclick="newannouncement()">
              <img src="../Images/NewLetter.png" class="d-card-icon" />
              <div class="d-card-label">&#128240; News Letter</div>
            </div>

            <div class="d-card" onclick="NewsCirculars()">
              <img src="../Images/circular.png" class="d-card-icon" />
              <div class="d-card-label">&#128196; Circulars</div>
            </div>

            <div class="d-card" onclick="PTA()">
              <img src="../Images/studentpta.png" class="d-card-icon" />
              <div class="d-card-label">&#128101; PTA Details</div>
            </div>

            <div class="d-card" onclick="examtimetable()">
              <img src="../Images/examtt.png" class="d-card-icon" />
              <div class="d-card-label">&#128221; Exam Schedule</div>
            </div>

            <!-- Row 3 -->
            <div class="d-card" onclick="Photo()">
              <img src="../Images/Digi-IDCard.png" class="d-card-icon" />
              <div class="d-card-label">&#129706; Digi ID-Card</div>
            </div>

            <div class="d-card" onclick="busdetails()">
              <img src="../Images/studentbus.png" class="d-card-icon" />
              <div class="d-card-label">&#128652; Bus Details</div>
            </div>

            <div class="d-card" onclick="examresult()">
              <img src="../Images/studentresult.png" class="d-card-icon" />
              <div class="d-card-label">&#128202; Exam Result</div>
            </div>

            <!-- CTA -->
            <div class="d-card cta" onclick="MyRequestform()">
              <img src="../Images/Request.png" class="d-card-icon" style="filter:brightness(10);" />
              <div class="d-card-label">&#128221; Request For</div>
            </div>

            <div class="d-card cta" onclick="mymoti()">
              <img src="../Images/suggestion.png" class="d-card-icon" style="filter:brightness(10);" />
              <div class="d-card-label">&#128161; Suggestion For</div>
            </div>

            <div class="d-card cta" onclick="MyMSGP()">
              <img src="../Images/studentmymsg.png" class="d-card-icon" style="filter:brightness(10);" />
              <div class="d-card-label">&#128172; Admission Enquiry</div>
            </div>

            <div class="d-card cta" onclick="SAssment()">
              <img src="../Images/MarkAssessment.png" class="d-card-icon" style="filter:brightness(10);" />
              <div class="d-card-label">&#128200; Mark Assessment</div>
            </div>

          </div>
        </div>

        <!-- Digi ID Card Modal -->
        <style>
          .id-modal-overlay {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.6);
            z-index: 9999;
            backdrop-filter: blur(4px);
            justify-content: center;
            align-items: center;
          }

          .id-modal-overlay.active {
            display: flex;
            animation: fadeIn 0.3s;
          }

          @keyframes fadeIn {
            from {
              opacity: 0;
            }

            to {
              opacity: 1;
            }
          }

          .id-card-wrapper {
            position: relative;
            background: linear-gradient(135deg, #add8e6 0%, #87ceeb 100%);
            width: 330px;
            border-radius: 18px;
            box-shadow: 0 15px 45px rgba(0, 0, 0, 0.3);
            padding: 25px 22px;
            font-family: 'Poppins', sans-serif;
            text-align: center;
            color: #000;
          }

          .id-close-btn {
            position: absolute;
            top: -15px;
            right: -15px;
            background: #fff;
            border: none;
            font-size: 20px;
            color: #ef4444;
            width: 35px;
            height: 35px;
            border-radius: 50%;
            box-shadow: 0 4px 10px rgba(0, 0, 0, 0.2);
            cursor: pointer;
            z-index: 10;
            display: flex;
            align-items: center;
            justify-content: center;
            transition: background 0.2s;
          }

          .id-close-btn:hover {
            background: #fee2e2;
          }

          .id-header-row {
            display: flex;
            align-items: center;
            gap: 15px;
            margin-bottom: 20px;
          }

          .id-logo {
            width: 65px;
            height: 65px;
            border-radius: 50%;
            border: 3px solid #fff;
            background: #fff;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
          }

          .id-school-name {
            font-size: 16px;
            font-weight: 800;
            text-align: left;
            line-height: 1.2;
            font-family: 'Comic Sans MS', cursive, sans-serif;
            letter-spacing: 0.5px;
          }

          .id-photo-container {
            width: 140px;
            height: 140px;
            margin: 0 auto 20px auto;
            border-radius: 12px;
            border: 4px solid #fff;
            overflow: hidden;
            background: #fff;
            box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
          }

          .id-photo-container img {
            width: 100%;
            height: 100%;
            object-fit: cover;
          }

          .id-student-name {
            font-size: 17px;
            font-weight: 800;
            text-transform: uppercase;
            margin-bottom: 20px;
            font-family: 'Comic Sans MS', cursive, sans-serif;
            letter-spacing: 1px;
            color: #000;
          }

          .id-details-table {
            width: 100%;
            text-align: left;
            font-size: 13px;
            font-family: 'Comic Sans MS', cursive, sans-serif;
            border-collapse: separate;
            border-spacing: 0 8px;
          }

          .id-details-table td {
            font-weight: 600;
            padding: 0;
          }

          .id-details-table td:first-child {
            color: #555;
          }

          .id-details-table td:last-child {
            text-align: right;
            color: #000;
            font-weight: 800;
          }

          .id-barcode-img {
            width: 100%;
            height: 45px;
            margin-top: 20px;
            margin-bottom: 15px;
            object-fit: cover;
            border-radius: 2px;
          }

          .id-address {
            font-size: 11px;
            font-weight: 600;
            line-height: 1.4;
            font-family: 'Comic Sans MS', cursive, sans-serif;
            color: #333;
            margin-top: 5px;
          }
        </style>

        <div class="id-modal-overlay" id="idCardModal">
          <div class="id-card-wrapper">
            <button class="id-close-btn" type="button" onclick="closeIDCard()"><i
                class="fa-solid fa-xmark"></i></button>
            <div class="id-header-row">
              <img src="../Images/Picture3.png" class="id-logo" onerror="this.src='../Images/unknown.jpg';" />
              <div class="id-school-name" id="idSchoolName">EDUSOFTERP DEMO SCHOOL</div>
            </div>
            <div class="id-photo-container">
              <img id="idStudentPhoto" src="../Images/Student/NoPhoto.jpg" />
            </div>
            <div class="id-student-name" id="idStudentName">LOADING...</div>

            <table class="id-details-table">
              <tr>
                <td>Student Code</td>
                <td id="idStudentCode">-</td>
              </tr>
              <tr>
                <td>Roll No.</td>
                <td id="idRollNo">-</td>
              </tr>
              <tr>
                <td>Section</td>
                <td id="idSection">-</td>
              </tr>
              <tr>
                <td>Standard</td>
                <td id="idStandard">-</td>
              </tr>
              <tr>
                <td>Academic Year</td>
                <td id="idAcadYear">-</td>
              </tr>
            </table>

            <img id="idBarcodeImg" src="https://barcode.tec-it.com/barcode.ashx?data=123&code=Code128&hidehrt=1"
              class="id-barcode-img" alt="Barcode" />

            <div class="id-address" id="idSchoolAddress">
              LOADING ADDRESS...
            </div>
          </div>
        </div>

        <!-- FOOTER -->
        <div class="dash-footer">
          <a href="../ParentsLogin/AboutUs.aspx" class="f-link"><i class="fa-solid fa-address-card"></i> About Us</a>
          <span class="f-sep">|</span>
          <a href="../ParentsLogin/ContactUs.aspx" class="f-link"><i class="fa-solid fa-phone"></i> Contact Us</a>
          <span class="f-sep">|</span>
           <a href="<%=Session["Website"]%>" target="_blank" class="f-link"><i class="fa-solid fa-globe"></i>
            Website</a>
          <span class="f-sep">|</span>
          <a href="../ParentsLogin/Password.aspx" class="f-link f-pwd"><i class="fa-solid fa-key"></i> Change
            Password</a>
          <span class="f-sep">|</span>
          <span class="f-link f-rate"></span>
          <a href="https://play.google.com/store/apps/details?id=com.schoolProject.school_project" class="f-link"
            target="_blank">
            <i class="fa-solid fa-star"></i> Rate the APP</a>
        </div>

      </div>
    </form>
  </asp:Content>