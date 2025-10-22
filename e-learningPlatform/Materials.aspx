<%@ Page Title="Materials" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Materials.aspx.cs" Inherits="e_learningPlatform.Materials" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.tailwindcss.com"></script>

    <div class="p-6 space-y-6">
        <!-- Header -->
        <div class="flex items-center justify-between">
            <div>
                <h1 class="text-2xl font-bold text-gray-900">Materials</h1>
                <p class="text-gray-500">Manage course materials and assignments</p>
            </div>
            <asp:Button ID="btnAddMaterial" runat="server" Text="Add Material"
                CssClass="bg-indigo-600 text-white px-4 py-2 rounded-md hover:bg-indigo-700 transition"
                OnClick="btnAddMaterial_Click" />
        </div>

        <!-- Search -->
        <div class="flex justify-start">
            <asp:TextBox ID="txtSearch" runat="server" CssClass="border border-gray-300 rounded-md px-3 py-2 w-80"
                Placeholder="Search materials..." AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
        </div>

        <!-- Material Table -->
        <div class="overflow-hidden border border-gray-200 rounded-lg shadow-sm">
            <asp:GridView ID="gvMaterials" runat="server" AutoGenerateColumns="False"
                CssClass="min-w-full divide-y divide-gray-200"
                GridLines="None" OnRowCommand="gvMaterials_RowCommand">
                <HeaderStyle CssClass="bg-gray-50 text-left text-sm font-semibold text-gray-700 uppercase tracking-wider" />
                <RowStyle CssClass="bg-white text-sm text-gray-700 hover:bg-gray-50 transition" />

                <Columns>
                    <asp:BoundField DataField="materialtype" HeaderText="Type" HeaderStyle-CssClass="px-6 py-3"
                        ItemStyle-CssClass="px-6 py-4 font-medium text-gray-900" />
                    <asp:BoundField DataField="mastercoursename" HeaderText="Master Course" HeaderStyle-CssClass="px-6 py-3"
                        ItemStyle-CssClass="px-6 py-4" />
                    <asp:BoundField DataField="subcoursename" HeaderText="Sub Course" HeaderStyle-CssClass="px-6 py-3"
                        ItemStyle-CssClass="px-6 py-4" />
                    <asp:BoundField DataField="topicname" HeaderText="Topic" HeaderStyle-CssClass="px-6 py-3"
                        ItemStyle-CssClass="px-6 py-4" />
                    <asp:BoundField DataField="filepath" HeaderText="File" HeaderStyle-CssClass="px-6 py-3"
                        ItemStyle-CssClass="px-6 py-4 text-indigo-600 underline cursor-pointer" />

                    <asp:TemplateField HeaderText="Actions">
                        <HeaderStyle CssClass="px-6 py-3" />
                        <ItemStyle CssClass="px-6 py-4 flex gap-2" />
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete"
                                CommandName="DeleteMaterial"
                                CommandArgument='<%# Eval("materialid") %>'
                                CssClass="bg-red-500 hover:bg-red-600 text-white px-3 py-1 rounded-md text-sm" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <!-- Add Material Form (Hidden until button clicked) -->
        <asp:Panel ID="pnlAddMaterial" runat="server" Visible="false" CssClass="border border-gray-200 p-6 rounded-lg shadow space-y-4">
            <h2 class="text-lg font-semibold">Add New Material</h2>
            <div class="grid grid-cols-2 gap-4">
                <div>
                    <label class="block text-sm font-medium">Type</label>
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="border border-gray-300 rounded-md px-2 py-2 w-full">
                        <asp:ListItem Text="Select Type" Value=""></asp:ListItem>
                        <asp:ListItem Text="Material" Value="Material"></asp:ListItem>
                        <asp:ListItem Text="Assignment" Value="Assignment"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium">Master Course</label>
                    <asp:DropDownList ID="ddlMasterCourse" runat="server" CssClass="border border-gray-300 rounded-md px-2 py-2 w-full"></asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium">Sub Course</label>
                    <asp:DropDownList ID="ddlSubCourse" runat="server" CssClass="border border-gray-300 rounded-md px-2 py-2 w-full"></asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium">Topic</label>
                    <asp:DropDownList ID="ddlTopic" runat="server" CssClass="border border-gray-300 rounded-md px-2 py-2 w-full"></asp:DropDownList>
                </div>

                <div class="col-span-2">
                    <label class="block text-sm font-medium">Upload File</label>
                    <asp:FileUpload ID="fileUpload" runat="server" CssClass="w-full" />
                </div>
            </div>
            <asp:Button ID="btnUploadMaterial" runat="server" Text="Upload Material"
                CssClass="mt-4 bg-indigo-600 text-white px-4 py-2 rounded-md hover:bg-indigo-700 transition"
                OnClick="btnUploadMaterial_Click" />
        </asp:Panel>
    </div>
</asp:Content>
