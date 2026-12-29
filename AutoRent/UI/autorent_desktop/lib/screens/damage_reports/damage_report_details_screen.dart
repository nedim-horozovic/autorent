import 'dart:convert';

import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/damage_report.dart';
import 'package:autorent_desktop/models/user.dart';
import 'package:autorent_desktop/providers/damage_report_provider.dart';
import 'package:autorent_desktop/providers/user_provider.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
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
  late DamageReportProvider _provider;
  DamageReport? _report;
  final Map<int, String> _photoContents = {};
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _provider = context.read<DamageReportProvider>();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    try {
      final report = await _provider.getById(widget.reportId);
      final contents = <int, String>{};
      for (final photo in report.photos ?? <DamageReportPhoto>[]) {
        if (photo.id == null) continue;
        final content = await _provider.getPhoto(widget.reportId, photo.id!);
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
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => _loading = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _runAction(Future<DamageReport> Function() action) async {
    try {
      await action();
      await _load();
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _assign() async {
    try {
      final users = await context.read<UserProvider>().get(
            filter: {
              'page': 1,
              'pageSize': 100,
              'includeTotalCount': true,
            },
          );
      final admins = (users.items ?? [])
          .where((user) => user.role == 'Admin' && user.id != null)
          .toList();
      if (!mounted) return;
      final selected = await showDialog<User>(
        context: context,
        builder: (dialogContext) => SimpleDialog(
          title: const Text('Assign to administrator'),
          children: admins
              .map(
                (admin) => SimpleDialogOption(
                  onPressed: () => Navigator.pop(dialogContext, admin),
                  child: Text(
                    '${admin.firstName ?? ''} ${admin.lastName ?? ''}'.trim(),
                  ),
                ),
              )
              .toList(),
        ),
      );
      if (selected?.id == null) return;
      await _runAction(() => _provider.assign(widget.reportId, userId: selected!.id));
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final report = _report;

    return MasterScreen(
      title: 'Damage report',
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: _loading
            ? const Center(child: CircularProgressIndicator())
            : report == null
                ? const Center(child: Text('Report was not found.'))
                : SingleChildScrollView(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        Row(
                          children: [
                            OutlinedButton.icon(
                              onPressed: () => Navigator.of(context).pop('reload'),
                              icon: const Icon(Icons.arrow_back),
                              label: const Text('Back'),
                            ),
                            const SizedBox(width: 16),
                            Expanded(
                              child: Text(
                                report.vehicleName ?? 'Damage report',
                                style: theme.textTheme.headlineSmall
                                    ?.copyWith(fontWeight: FontWeight.bold),
                              ),
                            ),
                            ..._actions(report),
                          ],
                        ),
                        const SizedBox(height: 20),
                        Card(
                          child: Padding(
                            padding: const EdgeInsets.all(20),
                            child: Column(
                              crossAxisAlignment: CrossAxisAlignment.start,
                              children: [
                                _row('Customer', report.userFullName),
                                _row('Type', report.type),
                                _row('Status', report.status),
                                _row('Assigned to', report.assignedToUserName),
                                _row('Created', _formatDateTime(report.createdAt)),
                                const SizedBox(height: 8),
                                Text(report.description ?? ''),
                              ],
                            ),
                          ),
                        ),
                        const SizedBox(height: 20),
                        Text(
                          'Photos',
                          style: theme.textTheme.titleMedium
                              ?.copyWith(fontWeight: FontWeight.bold),
                        ),
                        const SizedBox(height: 12),
                        if ((report.photos ?? []).isEmpty)
                          const Text('No photos attached.')
                        else
                          Wrap(
                            spacing: 12,
                            runSpacing: 12,
                            children: (report.photos ?? []).map((photo) {
                              final content = photo.id == null
                                  ? null
                                  : _photoContents[photo.id!];
                              return SizedBox(
                                width: 180,
                                height: 120,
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
                  ),
      ),
    );
  }

  List<Widget> _actions(DamageReport report) {
    final actions = <Widget>[];
    if (report.status != 'Resolved') {
      actions.add(
        OutlinedButton(
          onPressed: _assign,
          child: const Text('Assign'),
        ),
      );
    }
    if (report.status == 'Received') {
      actions.add(const SizedBox(width: 8));
      actions.add(
        FilledButton(
          onPressed: () => _runAction(() => _provider.start(widget.reportId)),
          child: const Text('Start'),
        ),
      );
    } else if (report.status == 'In progress') {
      actions.add(const SizedBox(width: 8));
      actions.add(
        FilledButton(
          onPressed: () => _runAction(() => _provider.resolve(widget.reportId)),
          child: const Text('Resolve'),
        ),
      );
    }
    return actions;
  }

  Widget _row(String label, String? value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 6),
      child: Row(
        children: [
          SizedBox(
            width: 110,
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.w600),
            ),
          ),
          Expanded(child: Text(value == null || value.isEmpty ? '—' : value)),
        ],
      ),
    );
  }
}

String _formatDateTime(String? value) {
  if (value == null || value.isEmpty) return '—';
  final parsed = DateTime.tryParse(value);
  if (parsed == null) return value;
  final local = parsed.toLocal();
  final month = local.month.toString().padLeft(2, '0');
  final day = local.day.toString().padLeft(2, '0');
  final hour = local.hour.toString().padLeft(2, '0');
  final minute = local.minute.toString().padLeft(2, '0');
  return '${local.year}-$month-$day $hour:$minute';
}
