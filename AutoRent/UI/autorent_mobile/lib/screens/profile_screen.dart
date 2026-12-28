import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/screens/change_password_screen.dart';
import 'package:autorent_mobile/screens/profile_settings_screen.dart';
import 'package:autorent_mobile/utils/session_navigator.dart';
import 'package:autorent_mobile/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../models/user.dart';
import '../providers/user_provider.dart';

class ProfileScreen extends StatefulWidget {
  const ProfileScreen({super.key});

  @override
  State<ProfileScreen> createState() => _ProfileScreenState();
}

class _ProfileScreenState extends State<ProfileScreen> {
  late UserProvider _userProvider;

  late User user;

  bool isLoading = true;

  @override
  void initState() {
    super.initState();

    _userProvider = context.read<UserProvider>();

    initData();
  }

  Future<void> initData() async {
    try {
      var result = await _userProvider.getProfile();

      setState(() {
        user = result;
        isLoading = false;
      });
    } on Exception catch (e) {
      alertBox(context, 'Error', e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    return SafeArea(
      child: SingleChildScrollView(
        child: isLoading
            ? CircularProgressIndicator()
            : Column(
                children: [
                  SizedBox(height: 40),
                  _buildProfileInfo(),
                  SizedBox(height: 40),
                  _buildProfileMenu(),
                ],
              ),
      ),
    );
  }

  Row _buildProfileInfo() {
    final hasImage = user.profileImageBase64 != null &&
        user.profileImageBase64!.isNotEmpty;

    return Row(
      mainAxisAlignment: MainAxisAlignment.center,
      children: [
        Column(
          children: [
            CircleAvatar(
              backgroundImage: hasImage
                  ? ImageFromBase64StringWithoutDimnesions(
                      user.profileImageBase64!,
                    )
                  : AssetImage("assets/images/no_profile.png"),
              radius: 70,
            ),
            const SizedBox(height: 20),
            Text(
              "${user.firstName} ${user.lastName}",
              style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
            ),
            Text(
              user.username ?? "No username",
              style: TextStyle(fontSize: 16, color: Colors.grey[600]),
            ),
            const SizedBox(height: 8),
            Text(user.email ?? ''),
            if (user.phoneNumber != null && user.phoneNumber!.isNotEmpty)
              Text(user.phoneNumber!),
            if (user.cityName != null && user.cityName!.isNotEmpty)
              Text(user.cityName!),
          ],
        ),
      ],
    );
  }

  Padding _buildProfileMenu() {
    return Padding(
      padding: const EdgeInsets.fromLTRB(26.0, 0, 26.0, 0),
      child: Card(
        elevation: 10,
        child: ListView(
          shrinkWrap: true,
          children: [
            ListTile(
              leading: Icon(Icons.pending),
              title: Text("Edit profile"),
              onTap: () async {
                var refresh = await Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => ProfileSettingsScreen(user: user),
                  ),
                );

                if (refresh == 'reload') {
                  initData();
                }
              },
            ),
            ListTile(
              leading: Icon(Icons.lock_outline),
              title: Text("Change password"),
              onTap: () {
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => ChangePasswordScreen(),
                  ),
                );
              },
            ),
            ListTile(
              leading: Icon(Icons.logout),
              title: Text("Log out"),
              onTap: () async {
                final leave = await showDialog<bool>(
                  context: context,
                  builder: (ctx) => AlertDialog(
                    title: Text("Log out"),
                    content: Text("Are you sure you want to log out?"),
                    actions: [
                      TextButton(
                        onPressed: () => Navigator.pop(ctx, false),
                        child: Text("Cancel"),
                      ),
                      TextButton(
                        onPressed: () => Navigator.pop(ctx, true),
                        child: Text("Log out"),
                      ),
                    ],
                  ),
                );
                if (leave != true || !mounted) return;
                await context.read<AuthProvider>().logout();
                SessionNavigator.returnToLogin();
              },
            ),
          ],
        ),
      ),
    );
  }
}
