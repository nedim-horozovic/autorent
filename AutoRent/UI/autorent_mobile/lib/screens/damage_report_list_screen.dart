import 'package:autorent_mobile/models/damage_report.dart';
import 'package:autorent_mobile/providers/damage_report_provider.dart';
import 'package:autorent_mobile/screens/damage_report_details_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class DamageReportListScreen extends StatefulWidget {
  const DamageReportListScreen({super.key});

  @override
  State<DamageReportListScreen> createState() => _DamageReportListScreenState();
}

class _DamageReportListScreenState extends State<DamageReportListScreen> {
  List<DamageReport> _reports = [];
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final reports = await context.read<DamageReportProvider>().getMine();
      if (!mounted) return;
      setState(() {
        _reports = reports;
        _loading = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _loading = false;
        _error = e.toString();
      });
    }
  }

  Future<void> _openDetails(DamageReport report) async {
    if (report.id == null) return;
    await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => DamageReportDetailsScreen(reportId: report.id!),
      ),
    );
    await _load();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('My reports')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : _reports.isEmpty
                  ? const Center(child: Text('No reports yet'))
                  : RefreshIndicator(
                      onRefresh: _load,
                      child: ListView.builder(
                        padding: const EdgeInsets.all(16),
                        itemCount: _reports.length,
                        itemBuilder: (context, index) {
                          final report = _reports[index];
                          return Card(
                            child: ListTile(
                              title: Text(report.vehicleName ?? ''),
                              subtitle: Text(
                                '${report.type ?? ''} · ${report.description ?? ''}',
                                maxLines: 2,
                                overflow: TextOverflow.ellipsis,
                              ),
                              trailing: Text(report.status ?? ''),
                              onTap: () => _openDetails(report),
                            ),
                          );
                        },
                      ),
                    ),
    );
  }
}
