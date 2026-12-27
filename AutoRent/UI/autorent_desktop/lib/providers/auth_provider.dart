import 'dart:convert';

import 'package:autorent_desktop/utils/api_config.dart';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;

class AuthProvider extends ChangeNotifier {
  bool _isAuthenticated = false;
  static String? _accesstoken;
  String? _refreshtoken;

  static String? get accesstoken => _accesstoken;
  String? get refreshtoken => _refreshtoken;

  String _baseUrl = "";

  AuthProvider() {
    _baseUrl = ApiConfig.accessBaseUrl;
  }

  bool get isAuthenticated => _isAuthenticated;

  Future login(String username, String password) async {
    var url = "$_baseUrl/login";
    var uri = Uri.parse(url);
    var headers = createHeaders();
    var body = jsonEncode({
      "username": username,
      "password": password
    });

    http.Response response = await http.post(uri, headers: headers, body: body);

    if (!isValidResponse(response)) {
      throw Exception("Unknown error");
    }

    var data = jsonDecode(response.body);
    _accesstoken = data['accesstoken'];
    _refreshtoken = data['refreshtoken'];

    final role = _roleFromToken(_accesstoken);
    if (role != 'Admin') {
      await _revokeIssuedToken();
      _clearSession();
      throw Exception("Only administrators can sign in to the desktop application.");
    }

    _isAuthenticated = true;
    notifyListeners();
  }

  bool isValidResponse(http.Response response) {
    if (response.statusCode < 299) {
      return true;
    } else if (response.statusCode == 401) {
      throw Exception("Unauthorized");
    } else {
      throw Exception("Something bad happened please try again");
    }
  }

  Future<void> logout() async {
    await _revokeIssuedToken();
    _clearSession();
    notifyListeners();
  }

  Map<String, String> createHeaders() {
    var headers = {
      "Content-Type": "application/json",
    };

    return headers;
  }

  String? _roleFromToken(String? token) {
    if (token == null || token.isEmpty) {
      return null;
    }

    final parts = token.split('.');
    if (parts.length < 2) {
      return null;
    }

    var payload = parts[1].replaceAll('-', '+').replaceAll('_', '/');
    switch (payload.length % 4) {
      case 2:
        payload += '==';
        break;
      case 3:
        payload += '=';
        break;
    }

    final decoded = jsonDecode(utf8.decode(base64Decode(payload)));
    if (decoded is Map<String, dynamic>) {
      return decoded['Role'] as String?;
    }
    return null;
  }

  Future<void> _revokeIssuedToken() async {
    final token = _accesstoken;
    if (token == null || token.isEmpty) {
      return;
    }

    try {
      await http.post(
        Uri.parse("$_baseUrl/Logout"),
        headers: {
          "Content-Type": "application/json",
          "Authorization": "Bearer $token",
        },
      );
    } catch (_) {
    }
  }

  void _clearSession() {
    _isAuthenticated = false;
    _accesstoken = null;
    _refreshtoken = null;
  }
}
