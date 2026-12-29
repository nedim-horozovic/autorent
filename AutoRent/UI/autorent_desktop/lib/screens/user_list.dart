import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/search_result.dart';
import 'package:autorent_desktop/models/user.dart';
import 'package:autorent_desktop/providers/user_provider.dart';
import 'package:autorent_desktop/screens/user_details_screen.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class UserList extends StatefulWidget {
  const UserList({super.key});

  @override
  State<UserList> createState() => _UserListState();
}

class _UserListState extends State<UserList> {
  late UserProvider _userProvider;
  SearchResult<User>? result;
  bool isLoading = true;
  int _page = 1;
  final int _pageSize = 10;

  final TextEditingController _nameController = TextEditingController();
  final TextEditingController _emailController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _userProvider = context.read<UserProvider>();
    _load();
  }

  @override
  void dispose() {
    _nameController.dispose();
    _emailController.dispose();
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
      final name = _nameController.text.trim();
      final email = _emailController.text.trim();
      if (name.isNotEmpty) {
        filter['name'] = name;
      }
      if (email.isNotEmpty) {
        filter['email'] = email;
      }

      final data = await _userProvider.get(filter: filter);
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

  Future<void> _openDetails(User user) async {
    if (user.id == null) return;
    await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => UserDetailsScreen(userId: user.id!),
      ),
    );
    if (!mounted) return;
    await _load();
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    return MasterScreen(
      title: "Users",
      child: Padding(
        padding: const EdgeInsets.all(24.0),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            _buildPageHeader(theme),
            const SizedBox(height: 20),
            _buildSearchCard(theme),
            const SizedBox(height: 16),
            if (isLoading)
              const Expanded(
                child: Center(child: CircularProgressIndicator()),
              )
            else
              _buildTable(theme),
            if (!isLoading) _buildPager(theme),
          ],
        ),
      ),
    );
  }

  Widget _buildPageHeader(ThemeData theme) {
    return Row(
      children: [
        OutlinedButton.icon(
          onPressed: () => Navigator.of(context).pop(),
          icon: const Icon(Icons.arrow_back),
          label: const Text('Back'),
        ),
        const SizedBox(width: 16),
        Container(
          padding: const EdgeInsets.all(10),
          decoration: BoxDecoration(
            color: theme.colorScheme.primaryContainer,
            borderRadius: BorderRadius.circular(10),
          ),
          child: Icon(Icons.people_alt_outlined,
              color: theme.colorScheme.onPrimaryContainer, size: 28),
        ),
        const SizedBox(width: 14),
        Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text('Users',
                style: theme.textTheme.headlineSmall
                    ?.copyWith(fontWeight: FontWeight.bold)),
            Text('Search users by name or email',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline)),
          ],
        ),
      ],
    );
  }

  Widget _buildSearchCard(ThemeData theme) {
    return Card(
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: Padding(
        padding: const EdgeInsets.symmetric(horizontal: 16, vertical: 12),
        child: Row(
          children: [
            Expanded(
              child: TextField(
                controller: _nameController,
                decoration: InputDecoration(
                  labelText: "Search by name",
                  prefixIcon: const Icon(Icons.search),
                  border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(8)),
                  isDense: true,
                ),
                onSubmitted: (_) => _load(page: 1),
              ),
            ),
            const SizedBox(width: 12),
            Expanded(
              child: TextField(
                controller: _emailController,
                decoration: InputDecoration(
                  labelText: "Search by email",
                  prefixIcon: const Icon(Icons.email_outlined),
                  border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(8)),
                  isDense: true,
                ),
                onSubmitted: (_) => _load(page: 1),
              ),
            ),
            const SizedBox(width: 12),
            ElevatedButton.icon(
              onPressed: () => _load(page: 1),
              icon: const Icon(Icons.search),
              label: const Text("Search"),
            ),
          ],
        ),
      ),
    );
  }

  Expanded _buildTable(ThemeData theme) {
    final users = result?.items ?? [];

    if (users.isEmpty) {
      return Expanded(
        child: Center(
          child: Column(
            mainAxisSize: MainAxisSize.min,
            children: [
              Icon(Icons.people_outline,
                  size: 64, color: theme.colorScheme.outline),
              const SizedBox(height: 12),
              Text('No users found',
                  style: theme.textTheme.titleMedium
                      ?.copyWith(color: theme.colorScheme.outline)),
            ],
          ),
        ),
      );
    }

    return Expanded(
      child: Card(
        elevation: 2,
        shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
        clipBehavior: Clip.antiAlias,
        child: SingleChildScrollView(
          child: SingleChildScrollView(
            scrollDirection: Axis.horizontal,
            child: DataTable(
            headingRowColor: WidgetStateProperty.all(
                theme.colorScheme.primaryContainer.withValues(alpha: 0.5)),
            headingTextStyle: theme.textTheme.labelLarge?.copyWith(
                fontWeight: FontWeight.bold,
                color: theme.colorScheme.onSurface),
            dataRowMinHeight: 56,
            dataRowMaxHeight: 56,
            dividerThickness: 0.5,
            columnSpacing: 24,
            columns: const [
              DataColumn(label: Text("User")),
              DataColumn(label: Text("Username")),
              DataColumn(label: Text("Email")),
              DataColumn(label: Text("Role")),
              DataColumn(label: Text("City")),
              DataColumn(label: Text("Status")),
              DataColumn(label: Text("Actions")),
            ],
            rows: users.map((e) {
              final fullName =
                  '${e.firstName ?? ''} ${e.lastName ?? ''}'.trim();
              return DataRow(
                onSelectChanged: (_) => _openDetails(e),
                cells: [
                  DataCell(Text(fullName.isEmpty ? '—' : fullName)),
                  DataCell(Text(e.username ?? '—')),
                  DataCell(Text(e.email ?? '—')),
                  DataCell(Text(e.role == null || e.role!.isEmpty ? '—' : e.role!)),
                  DataCell(Text(e.cityName == null || e.cityName!.isEmpty
                      ? '—'
                      : e.cityName!)),
                  DataCell(Text((e.isActive ?? false) ? 'Active' : 'Inactive')),
                  DataCell(
                    TextButton(
                      onPressed: () => _openDetails(e),
                      child: const Text('Details'),
                    ),
                  ),
                ],
              );
            }).toList(),
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildPager(ThemeData theme) {
    return Padding(
      padding: const EdgeInsets.only(top: 12),
      child: Row(
        mainAxisAlignment: MainAxisAlignment.end,
        children: [
          Text(
            'Page $_page of $_totalPages',
            style: theme.textTheme.bodyMedium,
          ),
          const SizedBox(width: 12),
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
}
