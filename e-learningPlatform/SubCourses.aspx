<%@ Page Title="Sub Courses" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SubCourses.aspx.cs" Inherits="e_learningPlatform.SubCourse" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.tailwindcss.com"></script>

    <div class="max-w-5xl mx-auto p-6">
        <!-- Header -->
        <div class="flex items-center justify-between mb-6">
            <div>
                <h1 class="text-3xl font-bold text-gray-800">Sub Courses</h1>
                <p class="text-gray-500">Manage individual sub-courses under master categories</p>
            </div>
            <asp:Button ID="btnShowForm" runat="server" Text="Add Sub Course"
                CssClass="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg shadow transition"
                OnClick="btnShowForm_Click" />
        </div>

        <!-- Add Course Form -->
        <asp:Panel ID="pnlAddSubCourse" runat="server" Visible="false"
            CssClass="bg-white p-6 rounded-2xl shadow-md border border-gray-200 mb-8">
            <h3 class="text-xl font-semibold text-gray-800 mb-4">Add New Sub Course</h3>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-4">
                <div>
                    <label class="block text-sm font-medium text-gray-700 mb-1">Course Name</label>
                    <asp:TextBox ID="txtCourseName" runat="server" CssClass="w-full border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 p-2" />
                </div>

                <div>
                    <label class="block text-sm font-medium text-gray-700 mb-1">Master Course</label>
                    <asp:DropDownList ID="ddlMasterCourse" runat="server"
                        CssClass="w-full border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 p-2"></asp:DropDownList>
                </div>

                <div>
                    <label class="block text-sm font-medium text-gray-700 mb-1">Price</label>
                    <asp:TextBox ID="txtPrice" runat="server" CssClass="w-full border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 p-2" />
                </div>

                <div>
                    <label class="block text-sm font-medium text-gray-700 mb-1">Image URL</label>
                    <asp:TextBox ID="txtImageUrl" runat="server" CssClass="w-full border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 p-2" />
                </div>

                <div>
                    <label class="block text-sm font-medium text-gray-700 mb-1">Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server"
                        CssClass="w-full border-gray-300 rounded-lg focus:ring-2 focus:ring-blue-500 p-2">
                        <asp:ListItem Text="Active" Value="Active" />
                        <asp:ListItem Text="Inactive" Value="Inactive" />
                    </asp:DropDownList>
                </div>
            </div>

            <div class="flex gap-3 mt-6">
                <asp:Button ID="btnAddSubCourse" runat="server" Text="Save"
                    CssClass="bg-blue-600 hover:bg-blue-700 text-white px-5 py-2 rounded-lg shadow transition" OnClick="btnAddSubCourse_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                    CssClass="bg-gray-300 hover:bg-gray-400 text-gray-800 px-5 py-2 rounded-lg transition" OnClick="btnCancel_Click" />
            </div>
        </asp:Panel>

        <!-- Search -->
        <div class="mb-5">
            <asp:TextBox ID="txtSearch" runat="server"
                CssClass="w-full md:w-1/3 border border-gray-300 rounded-lg p-2 focus:ring-2 focus:ring-blue-500"
                placeholder="🔍 Search courses..." AutoPostBack="True" OnTextChanged="txtSearch_TextChanged" />
        </div>

        <!-- Grid -->
        <div class="overflow-x-auto bg-white rounded-2xl shadow-md border border-gray-200">
            <asp:GridView ID="GridSubCourses" runat="server" AutoGenerateColumns="False"
                CssClass="min-w-full divide-y divide-gray-200 text-left" GridLines="None" OnRowCommand="GridSubCourses_RowCommand">
                <Columns>
                    <asp:TemplateField HeaderText="Image">
                        <ItemTemplate>
                            <img src='<%# Eval("ImageUrl") %>' alt="Course"
                                class="h-10 w-10 rounded-lg object-cover" />
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:BoundField DataField="Name" HeaderText="Course Name" />
                    <asp:BoundField DataField="MasterCourse" HeaderText="Master Course" />
                    <asp:BoundField DataField="Price" HeaderText="Price (₹)" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />

                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton runat="server" CommandName="DeleteCourse"
                                CommandArgument='<%# Eval("Id") %>'
                                CssClass="text-red-600 hover:text-red-800 font-medium">Delete</asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>

                <HeaderStyle CssClass="bg-gray-100 text-gray-700 uppercase text-sm font-semibold" />
                <RowStyle CssClass="hover:bg-gray-50 transition" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>
