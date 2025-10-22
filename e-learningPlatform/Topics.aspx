<%@ Page Title="Topics" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Topics.aspx.cs" Inherits="e_learningPlatform.Topics" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.tailwindcss.com"></script>

    <div class="p-6 space-y-8 bg-gray-50 min-h-screen">

        <div class="flex items-center justify-between border-b pb-4">
            <div>
                <h1 class="text-3xl font-bold text-gray-800">📚 Topics</h1>
                <p class="text-gray-500 mt-1 text-sm">Manage course topics and their associated videos</p>
            </div>
            <asp:Button ID="btnToggleAdd" runat="server" Text="+ Add Topic"
                CssClass="inline-flex items-center gap-2 h-10 px-5 bg-indigo-600 text-white rounded-md font-medium shadow hover:bg-indigo-700 hover:shadow-lg transition-all duration-200"
                OnClick="btnToggleAdd_Click" />
        </div>

        <asp:Panel ID="pnlAddTopic" runat="server" Visible="false"
            CssClass="border border-gray-200 rounded-xl p-6 bg-white shadow-md transition-all duration-300">
            <h2 class="text-xl font-semibold text-gray-800 mb-4">Create New Topic</h2>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-5">
                <div class="space-y-2">
                    <label for="txtTopicName" class="text-sm font-medium text-gray-700">Topic Name</label>
                    <asp:TextBox ID="txtTopicName" runat="server"
                        CssClass="w-full h-10 border border-gray-300 rounded-md px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                        Placeholder="Enter topic name" />
                </div>

                <div class="space-y-2">
                    <label for="ddlMasterCourse" class="text-sm font-medium text-gray-700">Master Course</label>
                    <asp:DropDownList ID="ddlMasterCourse" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlMasterCourse_SelectedIndexChanged"
                        CssClass="w-full h-10 border border-gray-300 rounded-md px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"></asp:DropDownList>
                </div>

                <div class="space-y-2">
                    <label for="ddlSubCourse" class="text-sm font-medium text-gray-700">Sub Course</label>
                    <asp:DropDownList ID="ddlSubCourse" runat="server"
                        CssClass="w-full h-10 border border-gray-300 rounded-md px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"></asp:DropDownList>
                </div>

                <div class="space-y-2">
                    <label for="txtVideoURL" class="text-sm font-medium text-gray-700">Video URL</label>
                    <asp:TextBox ID="txtVideoURL" runat="server"
                        CssClass="w-full h-10 border border-gray-300 rounded-md px-3 py-2 text-sm focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                        Placeholder="https://youtube.com/..." />
                </div>
            </div>

            <div class="mt-5">
                <asp:Button ID="btnAddTopic" runat="server" Text="Create Topic"
                    CssClass="w-full bg-indigo-600 text-white h-10 rounded-md font-medium shadow hover:bg-indigo-700 hover:shadow-lg transition-all duration-200"
                    OnClick="btnAddTopic_Click" />
            </div>
        </asp:Panel>

        <div class="flex justify-end">
            <asp:TextBox ID="txtSearch" runat="server"
                CssClass="w-full md:w-80 h-10 border border-gray-300 rounded-md px-4 py-2 text-sm placeholder-gray-400 focus:ring-2 focus:ring-indigo-500 focus:border-indigo-500 outline-none"
                Placeholder="🔍 Search topics..." AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" />
        </div>

        <div class="border border-gray-200 rounded-xl overflow-hidden shadow bg-white">
            <asp:GridView ID="gvTopics" runat="server" AutoGenerateColumns="False"
                CssClass="min-w-full text-sm text-left text-gray-700 border-collapse" GridLines="None"
                OnRowCommand="gvTopics_RowCommand">

                <HeaderStyle CssClass="bg-indigo-600 text-white text-sm font-semibold uppercase tracking-wide" />
                <RowStyle CssClass="border-b border-gray-100 hover:bg-gray-50 transition-colors" />

                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Topic Name" HtmlEncode="false" />
                    <asp:BoundField DataField="MasterCourse" HeaderText="Master Course" HtmlEncode="false" />
                    <asp:BoundField DataField="SubCourse" HeaderText="Sub Course" HtmlEncode="false" />

                    <asp:TemplateField HeaderText="Video">
                        <ItemTemplate>
                            <a href='<%# Eval("VideoURL") %>' target="_blank"
                               class="text-indigo-600 hover:text-indigo-800 hover:underline flex items-center gap-1">
                                View
                                <svg xmlns="http://www.w3.org/2000/svg" class="h-3 w-3" fill="none" viewBox="0 0 24 24"
                                      stroke="currentColor">
                                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                           d="M18 13v6H6V7h6m6-2h-4a2 2 0 00-2 2v4m4-4l-8 8" />
                                </svg>
                            </a>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <div class="flex justify-end">
                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteTopic"
                                                CommandArgument='<%# Eval("Id") %>'
                                                CssClass="flex items-center justify-center h-8 w-8 text-red-500 hover:bg-red-50 rounded-md transition-all duration-150"
                                                ToolTip="Delete">
                                    <svg xmlns="http://www.w3.org/2000/svg" class="h-4 w-4" fill="none"
                                        viewBox="0 0 24 24" stroke="currentColor">
                                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2"
                                                d="M6 18L18 6M6 6l12 12" />
                                    </svg>
                                </asp:LinkButton>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>