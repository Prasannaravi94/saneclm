<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Slide_Setup.aspx.cs" Inherits="MasterFiles_Options_Slide_Setup" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Slide Setup</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@4.5.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background-color: #f8f9fa;
            font-family: Arial, sans-serif;
        }

        .card-header {
            background-color: #114f92;
            color: white;
        }

        .card-body {
            background-color: #ffffff;
        }

        .designation-area {
            padding: 15px;
            background-color: #f1f1f1;
            border-radius: 5px;
        }

        .label {
            font-weight: bold;
            color: #495057;
        }

        .btn-primary {
            background-color: #007bff;
            border-color: #007bff;
        }

        .btn-primary:hover {
            background-color: #0056b3;
            border-color: #004085;
        }

        .feedback-label {
            font-size: 16px;
            font-weight: bold;
            color: #28a745;
        }

        .container, .container-sm {
            max-width: 430px;
        }

        /* Link "T" style */
        .link-t {
            color: #007bff;
            cursor: pointer;
            text-decoration: none;
        }

        .link-t:hover {
            text-decoration: underline;
        }

        /* Modal styling */
        .modal-content {
            background-color: #fff;
            border-radius: 5px;
        }
    </style>
</head>
<body>

    <form id="form1" runat="server">
        <div class="container mt-5">
       
            <div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-labelledby="exampleModalLabel" aria-hidden="true">
                <div class="modal-dialog" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="exampleModalLabel">Slide Memory Allocated</h5>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="designation-area clearfix">
                                <div class="form-group">
                                    <label class="label" for="SlideMemory">Allocated In GB</label>
                                    <asp:DropDownList ID="SlideMemory" runat="server" CssClass="form-control">
                                        <asp:ListItem Value="1" Text="1"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="2"></asp:ListItem>
                                        <asp:ListItem Value="3" Text="3"></asp:ListItem>
                                        <asp:ListItem Value="4" Text="4"></asp:ListItem>
                                        <asp:ListItem Value="5" Text="5"></asp:ListItem>
                                        <asp:ListItem Value="6" Text="6"></asp:ListItem>
                                        <asp:ListItem Value="7" Text="7"></asp:ListItem>
                                        <asp:ListItem Value="8" Text="8"></asp:ListItem>
                                        <asp:ListItem Value="9" Text="9"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                        <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                        <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                        <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                        <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                        <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                        <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                        <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                        <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                        <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                        <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <asp:Button ID="btnsave" runat="server" Text="Save" OnClick="Save_btn" CssClass="btn btn-primary" />
                                <asp:Button ID="btnclose" runat="server" Text="Close" OnClick="Close_btn" CssClass="btn btn-secondary" />
                                <br />
                                <br />
                                <asp:Label runat="server" ID="Slide" CssClass="feedback-label"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://code.jquery.com/jquery-3.5.1.slim.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.5.2/dist/js/bootstrap.bundle.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function() {
            $('#exampleModal').modal('show'); 
        });
    </script>

</body>
</html>
