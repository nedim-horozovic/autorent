import 'package:autorent_mobile/screens/login_screen.dart';
import 'package:flutter/material.dart';

class SessionNavigator {
  static final GlobalKey<NavigatorState> key = GlobalKey<NavigatorState>();

  static void returnToLogin() {
    final navigator = key.currentState;
    if (navigator == null) {
      return;
    }

    navigator.pushAndRemoveUntil(
      MaterialPageRoute(builder: (_) => LoginPage()),
      (route) => false,
    );
  }
}
