import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/reservation.dart';
import 'package:autorent_desktop/models/search_result.dart';
import 'package:autorent_desktop/providers/reservation_provider.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ReservationListScreen extends StatefulWidget {
  const ReservationListScreen({super.key});

  @override
  State<ReservationListScreen> createState() => _ReservationListScreenState();
}

class _ReservationListScreenState extends State<ReservationListScreen> {
  late ReservationProvider _provider;
  SearchResult<Reservation>? result;
  bool isLoading = true;
  int _page = 1;
  final int _pageSize = 10;
  String? _status;
  DateTime? _dateFrom;
  DateTime? _dateTo;
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _provider = context.read<ReservationProvider>();
    _load();
  }

  @override
  void dispose() {
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _load({int? page}) async {
    setState(() {
      isLoading = true;
      if (page != null) {
        _page = page;
      }
    });

    try {
      final filter = <String, dynamic>{
        'page': _page,
        'pageSize': _pageSize,
        'includeTotalCount': true,
      };
      final search = _searchController.text.trim();
      if (search.isNotEmpty) {
        filter['search'] = search;
      }
      if (_status != null && _status!.isNotEmpty) {
        filter['status'] = _status;
      }
      if (_dateFrom != null) {
        filter['dateFrom'] = _dateFrom!.toIso8601String();
      }
      if (_dateTo != null) {
        filter['dateTo'] = DateTime(
          _dateTo!.year,
          _dateTo!.month,
          _dateTo!.day,
          23,
          59,
          59,
        ).toIso8601String();
      }

      final data = await _provider.get(filter: filter);
      if (!mounted) return;
      setState(() {
        result = data;
        isLoading = false;
      });
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => isLoading = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  int get _totalPages {
    final total = result?.totalCount ?? 0;
    if (total == 0) return 1;
    return ((total - 1) ~/ _pageSize) + 1;
  }

  Future<void> _pickDate({required bool from}) async {
    final initial = from ? _dateFrom : _dateTo;
    final picked = await showDatePicker(
      context: context,
      initialDate: initial ?? DateTime.now(),
      firstDate: DateTime(2024),
      lastDate: DateTime(2035),
    );
    if (picked == null) return;
    setState(() {
      if (from) {
        _dateFrom = picked;
      } else {
        _dateTo = picked;
      }
    });
    await _load(page: 1);
  }

  Future<void> _openDetails(Reservation reservation) async {
    if (reservation.id == null) return;
    try {
      final details = await _provider.getById(reservation.id!);
      if (!mounted) return;
      await showDialog<void>(
        context: context,
        builder: (dialogContext) => _ReservationDetailsDialog(
          reservation: details,
        ),
      );
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _runAction(Future<void> Function() action) async {
    try {
      await action();
      await _load();
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(context, 'Error', e.toString());
    }
  }

  Future<void> _reject(Reservation reservation) async {
    if (reservation.id == null) return;
    final controller = TextEditingController();
    final reason = await showDialog<String>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Reject reservation'),
        content: TextField(
          controller: controller,
          decoration: const InputDecoration(
            labelText: 'Reason',
            border: OutlineInputBorder(),
          ),
          maxLines: 3,
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext),
            child: const Text('Cancel'),
          ),
          FilledButton(
            onPressed: () => Navigator.pop(dialogContext, controller.text.trim()),
            child: const Text('Reject'),
          ),
        ],
      ),
    );
    controller.dispose();
    if (reason == null) return;
    if (reason.isEmpty) {
      if (!mounted) return;
      alertBox(context, 'Error', 'Rejection reason is required.');
      return;
    }
    await _runAction(() => _provider.reject(reservation.id!, reason));
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return MasterScreen(
      title: 'Reservations',
      child: Padding(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _buildHeader(theme),
            const SizedBox(height: 20),
            _buildFilters(theme),
            const SizedBox(height: 16),
            if (isLoading)
              const Expanded(child: Center(child: CircularProgressIndicator()))
            else
              _buildTable(theme),
            if (!isLoading) _buildPager(theme),
          ],
        ),
      ),
    );
  }

  Widget _buildHeader(ThemeData theme) {
    return Row(
      children: [
        OutlinedButton.icon(
          onPressed: () => Navigator.of(context).pop(),
          icon: const Icon(Icons.arrow_back),
          label: const Text('Back'),
        ),
        const SizedBox(width: 16),
        Icon(Icons.event_note, color: theme.colorScheme.primary, size: 28),
        const SizedBox(width: 12),
        Expanded(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(
                'Reservations',
                style: theme.textTheme.headlineSmall
                    ?.copyWith(fontWeight: FontWeight.bold),
              ),
              Text(
                'Review requests and update reservation status',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline),
              ),
            ],
          ),
        ),
      ],
    );
  }

  Widget _buildFilters(ThemeData theme) {
    return Card(
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
        child: Column(
          children: [
            Row(
              children: [
                Expanded(
                  flex: 3,
                  child: TextField(
                    controller: _searchController,
                    decoration: InputDecoration(
                      labelText: 'Search by user or vehicle',
                      prefixIcon: const Icon(Icons.search),
                      border: OutlineInputBorder(
                        borderRadius: BorderRadius.circular(8),
                      ),
                      isDense: true,
                    ),
                    onSubmitted: (_) => _load(page: 1),
                  ),
                ),
                const SizedBox(width: 12),
                Expanded(
                  child: DropdownButtonFormField<String?>(
                    initialValue: _status,
                    decoration: InputDecoration(
                      labelText: 'Status',
                      border: OutlineInputBorder(
                        borderRadius: BorderRadius.circular(8),
                      ),
                      isDense: true,
                    ),
                    items: const [
                      DropdownMenuItem<String?>(
                        value: null,
                        child: Text('All statuses'),
                      ),
                      DropdownMenuItem<String?>(
                        value: 'Pending',
                        child: Text('Pending'),
                      ),
                      DropdownMenuItem<String?>(
                        value: 'Confirmed',
                        child: Text('Confirmed'),
                      ),
                      DropdownMenuItem<String?>(
                        value: 'Active',
                        child: Text('Active'),
                      ),
                      DropdownMenuItem<String?>(
                        value: 'Completed',
                        child: Text('Completed'),
                      ),
                      DropdownMenuItem<String?>(
                        value: 'Cancelled',
                        child: Text('Cancelled'),
                      ),
                    ],
                    onChanged: (value) {
                      setState(() => _status = value);
                      _load(page: 1);
                    },
                  ),
                ),
                const SizedBox(width: 12),
                ElevatedButton.icon(
                  onPressed: () => _load(page: 1),
                  icon: const Icon(Icons.search),
                  label: const Text('Search'),
                ),
              ],
            ),
            const SizedBox(height: 12),
            Row(
              children: [
                OutlinedButton.icon(
                  onPressed: () => _pickDate(from: true),
                  icon: const Icon(Icons.date_range),
                  label: Text(
                    _dateFrom == null
                        ? 'Date from'
                        : _formatDate(_dateFrom!.toIso8601String()),
                  ),
                ),
                const SizedBox(width: 12),
                OutlinedButton.icon(
                  onPressed: () => _pickDate(from: false),
                  icon: const Icon(Icons.date_range),
                  label: Text(
                    _dateTo == null
                        ? 'Date to'
                        : _formatDate(_dateTo!.toIso8601String()),
                  ),
                ),
                const SizedBox(width: 12),
                TextButton(
                  onPressed: () {
                    setState(() {
                      _dateFrom = null;
                      _dateTo = null;
                    });
                    _load(page: 1);
                  },
                  child: const Text('Clear dates'),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildTable(ThemeData theme) {
    final items = result?.items ?? [];
    if (items.isEmpty) {
      return Expanded(
        child: Center(
          child: Text(
            'No reservations found',
            style: theme.textTheme.titleMedium
                ?.copyWith(color: theme.colorScheme.outline),
          ),
        ),
      );
    }

    return Expanded(
      child: Card(
        elevation: 2,
        clipBehavior: Clip.antiAlias,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
        child: SingleChildScrollView(
          child: DataTable(
            headingRowColor: WidgetStateProperty.all(
              theme.colorScheme.primaryContainer.withValues(alpha: 0.5),
            ),
            columns: const [
              DataColumn(label: Text('User')),
              DataColumn(label: Text('Vehicle')),
              DataColumn(label: Text('Start')),
              DataColumn(label: Text('End')),
              DataColumn(label: Text('Total')),
              DataColumn(label: Text('Status')),
              DataColumn(label: Text('Actions')),
            ],
            rows: items.map((item) {
              return DataRow(
                onSelectChanged: (_) => _openDetails(item),
                cells: [
                  DataCell(Text(item.userFullName ?? '')),
                  DataCell(Text(item.vehicleName ?? '')),
                  DataCell(Text(_formatDateTime(item.startAt))),
                  DataCell(Text(_formatDateTime(item.endAt))),
                  DataCell(Text(_priceLabel(item))),
                  DataCell(Text(item.status ?? '')),
                  DataCell(
                    Row(
                      mainAxisSize: MainAxisSize.min,
                      children: _actionsFor(item),
                    ),
                  ),
                ],
              );
            }).toList(),
          ),
        ),
      ),
    );
  }

  List<Widget> _actionsFor(Reservation item) {
    final actions = <Widget>[
      IconButton(
        tooltip: 'Details',
        icon: const Icon(Icons.visibility_outlined),
        onPressed: () => _openDetails(item),
      ),
    ];

    if (item.id == null) {
      return actions;
    }

    if (item.status == 'Pending') {
      actions.addAll([
        TextButton(
          onPressed: () => _runAction(() => _provider.confirm(item.id!)),
          child: const Text('Confirm'),
        ),
        TextButton(
          onPressed: () => _reject(item),
          child: const Text('Reject'),
        ),
      ]);
    } else if (item.status == 'Confirmed') {
      actions.addAll([
        TextButton(
          onPressed: () => _runAction(() => _provider.pickUp(item.id!)),
          child: const Text('Pick up'),
        ),
        TextButton(
          onPressed: () => _runAction(() => _provider.cancel(item.id!)),
          child: const Text('Cancel'),
        ),
      ]);
    } else if (item.status == 'Active') {
      actions.add(
        TextButton(
          onPressed: () => _runAction(() => _provider.complete(item.id!)),
          child: const Text('Return'),
        ),
      );
    }

    return actions;
  }

  Widget _buildPager(ThemeData theme) {
    return Padding(
      padding: const EdgeInsets.only(top: 12),
      child: Row(
        children: [
          Text(
            'Page $_page of $_totalPages',
            style: theme.textTheme.bodyMedium,
          ),
          const Spacer(),
          OutlinedButton(
            onPressed: _page > 1 ? () => _load(page: _page - 1) : null,
            child: const Text('Previous'),
          ),
          const SizedBox(width: 8),
          OutlinedButton(
            onPressed: _page < _totalPages ? () => _load(page: _page + 1) : null,
            child: const Text('Next'),
          ),
        ],
      ),
    );
  }

  String _priceLabel(Reservation reservation) {
    final price = reservation.totalPrice?.toStringAsFixed(2) ?? '0.00';
    final currency = reservation.currency ?? 'EUR';
    return '$price $currency';
  }
}

class _ReservationDetailsDialog extends StatelessWidget {
  const _ReservationDetailsDialog({required this.reservation});

  final Reservation reservation;

  @override
  Widget build(BuildContext context) {
    final history = reservation.statusHistory ?? [];
    return AlertDialog(
      title: Text(reservation.vehicleName ?? 'Reservation'),
      content: SizedBox(
        width: 520,
        child: SingleChildScrollView(
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            mainAxisSize: MainAxisSize.min,
            children: [
              Text('User: ${reservation.userFullName ?? '-'}'),
              Text('Period: ${_formatDateTime(reservation.startAt)} - ${_formatDateTime(reservation.endAt)}'),
              Text('Pickup: ${reservation.pickupLocationName ?? '-'}'),
              Text(
                'Total: ${reservation.totalPrice?.toStringAsFixed(2) ?? '0.00'} ${reservation.currency ?? 'EUR'}',
              ),
              Text('Status: ${reservation.status ?? '-'}'),
              const SizedBox(height: 16),
              const Text(
                'Status history',
                style: TextStyle(fontWeight: FontWeight.bold),
              ),
              const SizedBox(height: 8),
              if (history.isEmpty)
                const Text('No status history')
              else
                ...history.map(
                  (item) => Padding(
                    padding: const EdgeInsets.only(bottom: 8),
                    child: Text(
                      '${_formatDateTime(item.changedAt)}  ${item.fromStatus ?? '-'} -> ${item.toStatus ?? '-'}  ${item.changedByUserName ?? ''}${item.reason == null || item.reason!.isEmpty ? '' : '  ${item.reason}'}',
                    ),
                  ),
                ),
            ],
          ),
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.pop(context),
          child: const Text('Close'),
        ),
      ],
    );
  }
}

String _formatDate(String? value) {
  if (value == null || value.isEmpty) return '-';
  final parsed = DateTime.tryParse(value);
  if (parsed == null) return value;
  final local = parsed.toLocal();
  return '${local.year.toString().padLeft(4, '0')}-${local.month.toString().padLeft(2, '0')}-${local.day.toString().padLeft(2, '0')}';
}

String _formatDateTime(String? value) {
  if (value == null || value.isEmpty) return '-';
  final parsed = DateTime.tryParse(value);
  if (parsed == null) return value;
  final local = parsed.toLocal();
  final date = _formatDate(local.toIso8601String());
  final hour = local.hour.toString().padLeft(2, '0');
  final minute = local.minute.toString().padLeft(2, '0');
  return '$date $hour:$minute';
}
