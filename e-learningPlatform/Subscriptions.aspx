<%@ Page Title="Subscriptions" MasterPageFile="~/Site.Master" Language="C#" AutoEventWireup="true" CodeBehind="Subscriptions.aspx.cs" Inherits="e_learningPlatform.Subscriptions" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <script src="https://cdn.tailwindcss.com"></script>

    <div class="p-6 space-y-6">
        <!-- Header + Add Button -->
        <div class="flex justify-between items-center">
            <h1 class="text-2xl font-semibold text-gray-800">Subscriptions</h1>
            <asp:Button ID="btnAddSubscription" runat="server" Text="Add Subscription"
                CssClass="bg-blue-600 hover:bg-blue-700 text-white px-4 py-2 rounded-lg shadow-sm transition"
                OnClick="btnAddSubscription_Click" />
        </div>

        <!-- Add Subscription Form -->
        <asp:Panel ID="pnlAddForm" runat="server" Visible="false"
            CssClass="bg-white border border-gray-200 rounded-xl shadow-sm p-6 mt-4 space-y-6">

            <h2 class="text-xl font-semibold text-gray-800">Add Subscription</h2>

            <div class="space-y-4 border-t pt-4">
                <!-- Subscription Type -->
                <div>
                    <label class="block mb-1 font-medium text-gray-700">Subscription Type</label>
                    <asp:DropDownList ID="ddlSubscriptionType" runat="server"
                        CssClass="w-full border border-gray-300 rounded-lg px-3 py-2 focus:ring-blue-500 focus:outline-none bg-white">
                        <asp:ListItem Text="Select type" Value="" />
                        <asp:ListItem Text="Gold" Value="Gold" />
                        <asp:ListItem Text="Silver" Value="Silver" />
                        <asp:ListItem Text="Platinum" Value="Platinum" />
                    </asp:DropDownList>
                </div>

                <!-- Amount -->
                <div>
                    <label class="block mb-1 font-medium text-gray-700">Amount</label>
                    <asp:TextBox ID="txtAmount" runat="server" TextMode="Number" Placeholder="0"
                        CssClass="w-full border border-gray-300 rounded-lg px-3 py-2 focus:ring-blue-500 focus:outline-none bg-white" />
                </div>

                <!-- Image URL -->
                <div>
                    <label class="block mb-1 font-medium text-gray-700">Image URL</label>
                    <asp:TextBox ID="txtImageUrl" runat="server" Placeholder="https://..."
                        CssClass="w-full border border-gray-300 rounded-lg px-3 py-2 focus:ring-blue-500 focus:outline-none bg-white" />
                </div>

                <!-- Master Course -->
                <div>
                    <label class="block mb-1 font-medium text-gray-700">Master Course</label>
                    <asp:DropDownList ID="ddlMasterCourse" runat="server" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlMasterCourse_SelectedIndexChanged"
                        CssClass="w-full border border-gray-300 rounded-lg px-3 py-2 focus:ring-blue-500 focus:outline-none bg-white">
                        <asp:ListItem Text="Select master course" Value="" />
                    </asp:DropDownList>
                </div>

                <!-- Sub Courses -->
                <div id="divSubCourses" runat="server" Visible="false">
                    <label class="block mb-1 font-medium text-gray-700">Select Sub Courses</label>
                    <asp:CheckBoxList ID="chkSubCourses" runat="server"
                        CssClass="w-full border border-gray-300 rounded-lg p-3 max-h-48 overflow-y-auto space-y-1" />
                </div>

                <!-- Buttons -->
                <div class="flex space-x-3">
                    <asp:Button ID="btnCreateSubscription" runat="server" Text="Create Subscription"
                        CssClass="flex-1 bg-blue-600 hover:bg-blue-700 text-white py-2 rounded-lg shadow-sm transition"
                        OnClick="btnCreateSubscription_Click" />
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel"
                        CssClass="flex-1 bg-gray-200 hover:bg-gray-300 text-gray-700 py-2 rounded-lg transition"
                        OnClick="btnCancel_Click" />
                </div>
            </div>
        </asp:Panel>

        <!-- Existing Subscriptions -->
        <div class="bg-white border border-gray-200 rounded-xl shadow-sm p-6 mt-6">
            <h2 class="text-xl font-semibold text-gray-800 mb-4">Existing Subscriptions</h2>

            <asp:GridView ID="gvSubscriptions" runat="server" AutoGenerateColumns="False"
                CssClass="min-w-full border border-gray-300 rounded-lg text-gray-700"
                HeaderStyle-CssClass="bg-gray-100 font-semibold"
                RowStyle-CssClass="border-t"
                OnRowCommand="gvSubscriptions_RowCommand">

                <Columns>
                    <asp:BoundField DataField="subscriptionid" HeaderText="ID" ItemStyle-Width="5%" />
                    <asp:BoundField DataField="subscriptiontype" HeaderText="Type" />
                    <asp:BoundField DataField="amount" HeaderText="Amount" />
                    <asp:BoundField DataField="mastercourse" HeaderText="Master Course" />
                    <asp:BoundField DataField="image" HeaderText="Image URL" />

                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="10%">
                        <ItemTemplate>
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandName="DeleteSub"
                                CommandArgument='<%# Eval("subscriptionid") %>'
                                CssClass="bg-red-500 hover:bg-red-600 text-white px-3 py-1 rounded-lg text-sm transition" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
