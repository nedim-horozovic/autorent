import 'dart:convert';
import 'dart:typed_data';

import 'package:autorent_desktop/models/revenue_report.dart';
import 'package:autorent_desktop/models/top_vehicle_report.dart';
import 'package:autorent_desktop/providers/auth_provider.dart';
import 'package:autorent_desktop/utils/api_client_exception.dart';
import 'package:autorent_desktop/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class ReportProvider with ChangeNotifier {
  Future<RevenueReport> getRevenue(int year, int month) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}Reports/revenue?year=$year&month=$month',
    );
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return RevenueReport.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }

  Future<TopVehicleReport> getTopVehicles(int year, int month) async {
    final uri = Uri.parse(
      '${ApiConfig.resourceBaseUrl}Reports/top-vehicles?year=$year&month=$month',
    );
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return TopVehicleReport.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }

  Future<Uint8List> getRevenuePdf(int year, int month) {
    return _getPdf('Reports/revenue/pdf?year=$year&month=$month');
  }

  Future<Uint8List> getTopVehiclesPdf(int year, int month) {
    return _getPdf('Reports/top-vehicles/pdf?year=$year&month=$month');
  }

  Future<Uint8List> _getPdf(String path) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}$path');
    final response = await http.get(
      uri,
      headers: {
        'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
      },
    );
    _validate(response);
    return response.bodyBytes;
  }

  Map<String, String> _headers() {
    return {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
    };
  }

  void _validate(http.Response response) {
    if (response.statusCode < 299) {
      return;
    }
    if (response.statusCode == 401) {
      throw ApiClientException(
        'Your session has expired. Please sign in again.',
      );
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    throw ApiClientException(
      parsed ?? 'Request could not be completed. Please try again.',
    );
  }
}
