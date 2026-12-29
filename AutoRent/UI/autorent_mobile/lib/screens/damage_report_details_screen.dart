import 'dart:convert';

import 'package:autorent_mobile/models/damage_report.dart';
import 'package:autorent_mobile/providers/damage_report_provider.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class DamageReportDetailsScreen extends StatefulWidget {
  const DamageReportDetailsScreen({super.key, required this.reportId});

  final int reportId;

  @override
  State<DamageReportDetailsScreen> createState() =>
      _DamageReportDetailsScreenState();
}

class _DamageReportDetailsScreenState extends State<DamageReportDetailsScreen> {
  DamageReport? _report;
  final Map<int, String> _photoContents = {};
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
      final provider = context.read<DamageReportProvider>();
      final report = await provider.getById(widget.reportId);
      final contents = <int, String>{};
      for (final photo in report.photos ?? <DamageReportPhoto>[]) {
        if (photo.id == null) continue;
        final content = await provider.getPhoto(widget.reportId, photo.id!);
        if (content.base64Content != null) {
          contents[photo.id!] = content.base64Content!;
        }
      }
      if (!mounted) return;
      setState(() {
        _report = report;
        _photoContents
          ..clear()
          ..addAll(contents);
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

  @override
  Widget build(BuildContext context) {
    final report = _report;
    return Scaffold(
      appBar: AppBar(title: const Text('Report details')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : report == null
                  ? const Center(child: Text('Report was not found.'))
                  : ListView(
                      padding: const EdgeInsets.all(16),
                      children: [
                        Text(
                          report.vehicleName ?? '',
                          style: Theme.of(context)
                              .textTheme
                              .headlineSmall
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                        const SizedBox(height: 12),
                        _row('Status', report.status),
                        _row('Type', report.type),
                        _row('Assigned to', report.assignedToUserName),
                        _row('Created', _formatDateTime(report.createdAt)),
                        const SizedBox(height: 8),
                        Text(
                          report.description ?? '',
                        ),
                        const SizedBox(height: 16),
                        Text(
                          'Photos',
                          style: Theme.of(context)
                              .textTheme
                              .titleMedium
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                        const SizedBox(height: 8),
                        if ((report.photos ?? []).isEmpty)
                          const Text('No photos attached.')
                        else
                          Wrap(
                            spacing: 8,
                            runSpacing: 8,
                            children: (report.photos ?? []).map((photo) {
                              final content = photo.id == null
                                  ? null
                                  : _photoContents[photo.id!];
                              return SizedBox(
                                width: 140,
                                height: 100,
                                child: content == null
                                    ? const ColoredBox(
                                        color: Color(0x11000000),
                                        child: Icon(Icons.image_outlined),
                                      )
                                    : Image.memory(
                                        base64Decode(content),
                                        fit: BoxFit.cover,
                                      ),
                              );
                            }).toList(),
                          ),
                      ],
                    ),
    );
  }

  Widget _row(String label, String? value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 8),
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SizedBox(
            width: 110,
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.w600),
            ),
          ),
          Expanded(child: Text(value == null || value.isEmpty ? '-' : value)),
        ],
      ),
    );
  }
}

String _formatDateTime(String? value) {
  if (value == null || value.isEmpty) return '-';
  final parsed = DateTime.tryParse(value);
  if (parsed == null) return value;
  final local = parsed.toLocal();
  final date =
      '${local.year.toString().padLeft(4, '0')}-${local.month.toString().padLeft(2, '0')}-${local.day.toString().padLeft(2, '0')}';
  final hour = local.hour.toString().padLeft(2, '0');
  final minute = local.minute.toString().padLeft(2, '0');
  return '$date $hour:$minute';
}
