<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="e_learningPlatform.Register" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <title>Register - LearnHub</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600&display=swap" rel="stylesheet">
    <style>
        html, body {
            height: 100%;
            margin: 0;
            overflow: hidden;
            font-family: 'Inter', sans-serif;
        }

        :root {
            --primary: hsl(222.2, 47.4%, 11.2%);
            --primary-foreground: hsl(210, 40%, 98%);
            --background: hsl(0, 0%, 100%);
            --foreground: hsl(222.2, 84%, 4.9%);
            --accent: hsl(210, 40%, 96.1%);
            --muted: hsl(210, 40%, 96.1%);
            --border: hsl(214.3, 31.8%, 91.4%);
        }
    </style>
</head>

<body class="flex items-center justify-center h-screen bg-gradient-to-br from-[hsl(222.2,47.4%,11.2%)/0.1] via-white to-[hsl(210,40%,96.1%)/0.1]">

    <form id="form1" runat="server" class="w-full max-w-sm">
        <div class="bg-white rounded-2xl shadow-lg overflow-hidden">

            <!-- Header -->
            <div class="text-center p-5 border-b border-[hsl(214.3,31.8%,91.4%)]">
                <div class="flex justify-center mb-3">
                    <div class="p-3 bg-[hsl(222.2,47.4%,11.2%)] rounded-full">
                        <svg xmlns="http://www.w3.org/2000/svg"
                            class="h-6 w-6 text-[hsl(210,40%,98%)]"
                            fill="none" viewBox="0 0 24 24" stroke="currentColor">
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5"
                                d="M12 14l9-5-9-5-9 5 9 5z" />
                            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5"
                                d="M12 14l6.16-3.422a12.083 12.083 0 01-12.32 0L12 14zm0 0v5a9 9 0 0018 0v-5" />
                        </svg>
                    </div>
                </div>
                <h2 class="text-xl font-semibold text-[hsl(222.2,47.4%,11.2%)]">Create your account</h2>
                <p class="text-xs text-gray-500">Join LearnHub and start learning</p>
            </div>

            <!-- Form -->
            <div class="p-4 space-y-3">
                <!-- Full Name -->
                <div class="space-y-1">
                    <label for="txtName" class="text-sm font-medium text-[hsl(222.2,84%,4.9%)]">Full Name</label>
                    <asp:TextBox ID="txtName" runat="server" CssClass="w-full h-9 px-3 py-1.5 border border-[hsl(214.3,31.8%,91.4%)] rounded-md focus:outline-none focus:ring-2 focus:ring-[hsl(222.2,47.4%,11.2%)]" placeholder="John Doe"></asp:TextBox>
                </div>

                <!-- Email -->
                <div class="space-y-1">
                    <label for="txtEmail" class="text-sm font-medium text-[hsl(222.2,84%,4.9%)]">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="w-full h-9 px-3 py-1.5 border border-[hsl(214.3,31.8%,91.4%)] rounded-md focus:outline-none focus:ring-2 focus:ring-[hsl(222.2,47.4%,11.2%)]" TextMode="Email" placeholder="you@example.com"></asp:TextBox>
                </div>

                <!-- Password -->
                <div class="space-y-1">
                    <label for="txtPassword" class="text-sm font-medium text-[hsl(222.2,84%,4.9%)]">Password</label>
                    <asp:TextBox ID="txtPassword" runat="server" CssClass="w-full h-9 px-3 py-1.5 border border-[hsl(214.3,31.8%,91.4%)] rounded-md focus:outline-none focus:ring-2 focus:ring-[hsl(222.2,47.4%,11.2%)]" TextMode="Password" placeholder="Create a password"></asp:TextBox>
                </div>

                <div class="space-y-1">
                    <label for="fileProfilePic" class="text-sm font-medium text-[hsl(222.2,84%,4.9%)] block">Profile Picture (Optional)</label>
                    <asp:FileUpload ID="fileProfilePic" runat="server" CssClass="w-full text-sm text-gray-500 file:mr-4 file:py-2 file:px-4 file:rounded-md file:border-0 file:text-sm file:font-semibold file:bg-[hsl(210,40%,96.1%)] file:text-[hsl(222.2,47.4%,11.2%)] hover:file:bg-[hsl(214.3,31.8%,91.4%)]" />

                </div>

                <!-- Submit Button -->
                <asp:Button ID="btnRegister" runat="server" Text="Create account"
                    CssClass="w-full h-9 px-4 py-1.5 bg-[hsl(222.2,47.4%,11.2%)] text-[hsl(210,40%,98%)] rounded-md hover:bg-[hsl(222.2,47.4%,11.2%)/0.9] disabled:opacity-50"
                    OnClick="btnRegister_Click" />

                <!-- Link -->
                <div class="mt-3 text-center text-xs text-gray-600">
                    Already have an account? 
                    <a href="Login.aspx" class="text-[hsl(222.2,47.4%,11.2%)] hover:underline">Sign in here</a>
                </div>
            </div>
        </div>

        <!-- Toast Message -->
        <asp:Label ID="lblMessage" runat="server" CssClass="block text-center mt-3 text-xs text-red-500 font-medium"></asp:Label>
    </form>
</body>
</html>
