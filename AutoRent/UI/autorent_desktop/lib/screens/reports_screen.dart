import 'dart:io';
import 'dart:typed_data';

import 'package:autorent_desktop/models/revenue_report.dart';
import 'package:autorent_desktop/models/top_vehicle_report.dart';
import 'package:autorent_desktop/providers/report_provider.dart';
import 'package:flutter/material.dart';
import 'package:printing/printing.dart';
import 'package:provider/provider.dart';

class ReportsScreen extends StatefulWidget {
  const ReportsScreen({super.key});

  @override
  State<ReportsScreen> createState() => _ReportsScreenState();
}

class _ReportsScreenState extends State<ReportsScreen> {
  late int _year;
  late int _month;
  RevenueReport? _revenue;
  TopVehicleReport? _topVehicles;
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    final now = DateTime.now();
    _year = now.year;
    _month = now.month;
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final provider = context.read<ReportProvider>();
      final revenue = await provider.getRevenue(_year, _month);
      final topVehicles = await provider.getTopVehicles(_year, _month);
      if (!mounted) return;
      setState(() {
        _revenue = revenue;
        _topVehicles = topVehicles;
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

  Future<void> _download(String fileName, Future<Uint8List> Function() loader) async {
    try {
      final bytes = await loader();
      final downloads = Directory(
        '${Platform.environment['USERPROFILE']}\\Downloads',
      );
      if (!downloads.existsSync()) {
        downloads.createSync(recursive: true);
      }
      final file = File('${downloads.path}\\$fileName');
      await file.writeAsBytes(bytes, flush: true);
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text('Saved to ${file.path}')),
      );
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  Future<void> _print(Future<Uint8List> Function() loader) async {
    try {
      final bytes = await loader();
      await Printing.layoutPdf(onLayout: (_) async => bytes);
    } catch (e) {
      if (!mounted) return;
      ScaffoldMessenger.of(context).showSnackBar(
        SnackBar(content: Text(e.toString())),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    if (_loading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_error != null) {
      return Center(child: Text(_error!));
    }

    final revenue = _revenue!;
    final topVehicles = _topVehicles!;
    final maxRevenue = revenue.weeks.fold<double>(
      1,
      (max, week) => week.revenue > max ? week.revenue : max,
    );

    return SingleChildScrollView(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Row(
            children: [
              DropdownButton<int>(
                value: _month,
                items: List.generate(
                  12,
                  (index) => DropdownMenuItem(
                    value: index + 1,
                    child: Text(_monthName(index + 1)),
                  ),
                ),
                onChanged: (value) {
                  if (value == null) return;
                  setState(() => _month = value);
                  _load();
                },
              ),
              const SizedBox(width: 12),
              DropdownButton<int>(
                value: _year,
                items: List.generate(
                  4,
                  (index) {
                    final year = DateTime.now().year + 1 - index;
                    return DropdownMenuItem(
                      value: year,
                      child: Text('$year'),
                    );
                  },
                ),
                onChanged: (value) {
                  if (value == null) return;
                  setState(() => _year = value);
                  _load();
                },
              ),
            ],
          ),
          const SizedBox(height: 16),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Text(
                    'Monthly revenue',
                    style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 8),
                  Text(
                    'Total: ${revenue.totalRevenue.toStringAsFixed(2)} ${revenue.currency}',
                  ),
                  const SizedBox(height: 16),
                  SizedBox(
                    height: 180,
                    child: Row(
                      crossAxisAlignment: CrossAxisAlignment.end,
                      children: revenue.weeks.map((week) {
                        final height = 16 + (90 * week.revenue / maxRevenue);
                        return Expanded(
                          child: Padding(
                            padding: const EdgeInsets.symmetric(horizontal: 12),
                            child: Column(
                              mainAxisAlignment: MainAxisAlignment.end,
                              children: [
                                Text(week.revenue.toStringAsFixed(0)),
                                const SizedBox(height: 4),
                                Container(
                                  height: height,
                                  decoration: BoxDecoration(
                                    color: Theme.of(context).colorScheme.primary,
                                    borderRadius: BorderRadius.circular(4),
                                  ),
                                ),
                                const SizedBox(height: 6),
                                Text(week.label),
                              ],
                            ),
                          ),
                        );
                      }).toList(),
                    ),
                  ),
                  const SizedBox(height: 12),
                  Wrap(
                    spacing: 8,
                    children: [
                      FilledButton(
                        onPressed: () => _download(
                          'revenue-$_year-${_month.toString().padLeft(2, '0')}.pdf',
                          () => context
                              .read<ReportProvider>()
                              .getRevenuePdf(_year, _month),
                        ),
                        child: const Text('PDF revenue report'),
                      ),
                      OutlinedButton(
                        onPressed: () => _print(
                          () => context
                              .read<ReportProvider>()
                              .getRevenuePdf(_year, _month),
                        ),
                        child: const Text('Print revenue report'),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ),
          const SizedBox(height: 16),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  const Text(
                    'Top vehicles',
                    style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 8),
                  if (topVehicles.items.isEmpty)
                    const Padding(
                      padding: EdgeInsets.symmetric(vertical: 12),
                      child: Text('No reservations in this month'),
                    )
                  else
                    ...topVehicles.items.map(
                      (item) => ListTile(
                        contentPadding: EdgeInsets.zero,
                        title: Text(item.vehicleName),
                        subtitle: Text('${item.reservationCount} reservations'),
                        trailing: Text(
                          '${item.revenue.toStringAsFixed(2)} ${topVehicles.currency}',
                        ),
                      ),
                    ),
                  const SizedBox(height: 8),
                  Wrap(
                    spacing: 8,
                    children: [
                      FilledButton(
                        onPressed: () => _download(
                          'top-vehicles-$_year-${_month.toString().padLeft(2, '0')}.pdf',
                          () => context
                              .read<ReportProvider>()
                              .getTopVehiclesPdf(_year, _month),
                        ),
                        child: const Text('PDF top vehicles'),
                      ),
                      OutlinedButton(
                        onPressed: () => _print(
                          () => context
                              .read<ReportProvider>()
                              .getTopVehiclesPdf(_year, _month),
                        ),
                        child: const Text('Print top vehicles'),
                      ),
                    ],
                  ),
                ],
              ),
            ),
          ),
        ],
      ),
    );
  }

  String _monthName(int month) {
    const names = [
      'January',
      'February',
      'March',
      'April',
      'May',
      'June',
      'July',
      'August',
      'September',
      'October',
      'November',
      'December',
    ];
    return names[month - 1];
  }
}
