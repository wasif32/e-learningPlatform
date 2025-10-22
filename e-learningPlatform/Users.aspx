<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="e_learningPlatform.Users" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
    /* Users Page Styles based on your design tokens */
    .users-container { padding: 24px; display: flex; flex-direction: column; gap: 24px; }
    .users-header h1 { font-size: 2rem; font-weight: bold; }
    .users-header p { color: hsl(220 10% 45%); margin-top: 4px; }

    .search-box input { width: 384px; height: 40px; border: 1px solid hsl(220 15% 88%); border-radius: 0.375rem; padding: 0 12px; }
    .search-box input:focus { outline: none; box-shadow: 0 0 0 2px hsl(230 60% 55%); }

    .users-table { width: 100%; border-collapse: collapse; border: 1px solid hsl(220 15% 88%); border-radius: 0.5rem; overflow: hidden; }
    .users-table th { text-align: left; font-weight: 500; color: hsl(220 15% 45%); padding: 16px; }
    .users-table td { padding: 16px; font-size: 0.875rem; border-bottom: 1px solid hsl(220 15% 88%); vertical-align: middle; }
    .users-table tr:hover { background-color: rgba(220,220,220,0.3); transition: background-color 0.2s; }

    .badge-active { background-color: hsl(230 60% 55%); color: hsl(0 0% 100%); padding: 0.25rem 0.625rem; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; }
    .badge-inactive { background-color: hsl(220 15% 95%); color: hsl(220 15% 15%); padding: 0.25rem 0.625rem; border-radius: 9999px; font-size: 0.75rem; font-weight: 600; }

    .action-btn { background: none; border: none; cursor: pointer; width: 40px; height: 40px; display: flex; align-items: center; justify-content: center; border-radius: 0.25rem; transition: all 0.2s; }
    .action-btn:hover { background-color: hsl(280 65% 60%); color: white; }
</style>

<div class="users-container">
    <!-- Header -->
    <div class="users-header">
        <h1>Users</h1>
        <p>Manage platform users</p>
    </div>

    <!-- Search -->
    <div class="search-box">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="search-input" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" Placeholder="Search users..."></asp:TextBox>
    </div>

    <!-- Table -->
    <div class="table-container">
        <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" CssClass="users-table" GridLines="None">
            <Columns>
                <asp:BoundField DataField="name" HeaderText="Name" />
                <asp:BoundField DataField="email" HeaderText="Email" />
                <asp:TemplateField HeaderText="Status">
                    <ItemTemplate>
                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("status") %>' CssClass='<%# Eval("status").ToString().ToLower() == "active" ? "badge-active" : "badge-inactive" %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="createdat" HeaderText="Join Date" DataFormatString="{0:dd MMM yyyy}" />
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnDelete" runat="server" CommandArgument='<%# Eval("userid") %>' Text="Delete" CssClass="action-btn" OnClick="btnDelete_Click" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>
</div>

<!-- Include Remix Icons -->
<link href="https://cdn.jsdelivr.net/npm/remixicon@4.3.0/fonts/remixicon.css" rel="stylesheet" />

</asp:Content>
