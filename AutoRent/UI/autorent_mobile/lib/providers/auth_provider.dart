import 'dart:convert';

import 'package:autorent_mobile/utils/api_client_exception.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:autorent_mobile/utils/session_navigator.dart';
import 'package:flutter/material.dart';
import 'package:http/http.dart' as http;
import 'package:jwt_decoder/jwt_decoder.dart';

class AuthProvider extends ChangeNotifier {
  bool _isAuthenticated = false;
  static String? _accesstoken;
  String? _refreshtoken;
  static Map<String, dynamic>? _accessTokenDecoded;
  static AuthProvider? _current;

  static String? get accesstoken => _accesstoken;
  String? get refreshtoken => _refreshtoken;
  static Map<String, dynamic>? get accessTokenDecoded => _accessTokenDecoded;

  String _baseUrl = "";

  AuthProvider() {
    _baseUrl = ApiConfig.accessBaseUrl;
    _current = this;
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
    _isAuthenticated = true;
    _accessTokenDecoded = JwtDecoder.decode(_accesstoken ?? "");
    notifyListeners();
  }

  Future<void> register({
    required String firstName,
    required String lastName,
    required String email,
    required String username,
    required String password,
    String? phoneNumber,
  }) async {
    final response = await http.post(
      Uri.parse("$_baseUrl/Register"),
      headers: createHeaders(),
      body: jsonEncode({
        "firstName": firstName,
        "lastName": lastName,
        "email": email,
        "username": username,
        "password": password,
        "phoneNumber": phoneNumber,
        "isActive": true,
      }),
    );

    if (response.statusCode < 299) {
      return;
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    throw Exception(parsed ?? "Registration failed. Please try again.");
  }

  Future<String?> forgotPassword(String email) async {
    final response = await http.post(
      Uri.parse("$_baseUrl/ForgotPassword"),
      headers: createHeaders(),
      body: jsonEncode({"email": email}),
    );

    if (response.statusCode >= 299) {
      final parsed = ApiErrorParser.messageFromBody(response.body);
      throw Exception(parsed ?? "Password reset request failed. Please try again.");
    }

    final data = jsonDecode(response.body);
    final token = data['resetToken'];
    if (token is String && token.isNotEmpty) {
      return token;
    }
    return null;
  }

  Future<void> resetPassword({
    required String email,
    required String resetToken,
    required String newPassword,
    required String confirmNewPassword,
  }) async {
    final response = await http.post(
      Uri.parse("$_baseUrl/ResetPassword"),
      headers: createHeaders(),
      body: jsonEncode({
        "email": email,
        "resetToken": resetToken,
        "newPassword": newPassword,
        "confirmNewPassword": confirmNewPassword,
      }),
    );

    if (response.statusCode < 299) {
      return;
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    throw Exception(parsed ?? "Password reset failed. Please try again.");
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

  static void expireSession() {
    _current?._clearSession();
    _current?.notifyListeners();
    SessionNavigator.returnToLogin();
  }

  Map<String, String> createHeaders() {
    var headers = {
      "Content-Type": "application/json",
    };

    return headers;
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
    _accessTokenDecoded = null;
  }
}
