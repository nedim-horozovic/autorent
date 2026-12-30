import 'package:autorent_mobile/models/app_notification.dart';
import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/providers/notification_provider.dart';
import 'package:autorent_mobile/screens/change_password_screen.dart';
import 'package:autorent_mobile/screens/notification_list_screen.dart';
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
  List<AppNotification> _notifications = [];

  bool isLoading = true;

  @override
  void initState() {
    super.initState();

    _userProvider = context.read<UserProvider>();

    initData();
  }

  Future<void> initData() async {
    try {
      final notificationProvider = context.read<NotificationProvider>();
      var result = await _userProvider.getProfile();
      final notifications = await notificationProvider.getMine();

      if (!mounted) return;
      setState(() {
        user = result;
        _notifications = notifications.take(3).toList();
        isLoading = false;
      });
    } on Exception catch (e) {
      if (!mounted) return;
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
                  SizedBox(height: 24),
                  _buildRecentNotifications(),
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

  Padding _buildRecentNotifications() {
    return Padding(
      padding: const EdgeInsets.fromLTRB(26.0, 0, 26.0, 24.0),
      child: Card(
        elevation: 10,
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            ListTile(
              title: const Text('Recent notifications'),
              trailing: TextButton(
                onPressed: () {
                  Navigator.push(
                    context,
                    MaterialPageRoute(
                      builder: (context) => const NotificationListScreen(),
                    ),
                  ).then((_) => initData());
                },
                child: const Text('See all'),
              ),
            ),
            if (_notifications.isEmpty)
              const Padding(
                padding: EdgeInsets.fromLTRB(16, 0, 16, 16),
                child: Text('No notifications yet'),
              )
            else
              ..._notifications.map(
                (notification) => ListTile(
                  title: Text(notification.title ?? ''),
                  subtitle: Text(notification.message ?? ''),
                  trailing: Text(notification.statusLabel ?? ''),
                ),
              ),
          ],
        ),
      ),
    );
  }
}
