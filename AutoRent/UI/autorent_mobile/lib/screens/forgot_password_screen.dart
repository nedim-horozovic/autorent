import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/screens/reset_password_screen.dart';
import 'package:autorent_mobile/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ForgotPasswordScreen extends StatefulWidget {
  const ForgotPasswordScreen({super.key});

  @override
  State<ForgotPasswordScreen> createState() => _ForgotPasswordScreenState();
}

class _ForgotPasswordScreenState extends State<ForgotPasswordScreen> {
  final _emailController = TextEditingController();
  bool _saving = false;
  String? _resetToken;

  @override
  void dispose() {
    _emailController.dispose();
    super.dispose();
  }

  Future<void> _submit() async {
    final email = _emailController.text.trim();
    if (email.isEmpty) {
      alertBox(context, 'Error', 'Please enter your email.');
      return;
    }

    setState(() => _saving = true);
    try {
      final token = await context.read<AuthProvider>().forgotPassword(email);
      if (!mounted) return;
      setState(() => _resetToken = token);
      if (token == null) {
        alertBox(
          context,
          'Password reset',
          'If the email is registered, a reset token was created.',
        );
      }
    } on Exception catch (e) {
      if (!mounted) return;
      alertBox(
        context,
        'Error',
        e.toString().replaceFirst('Exception: ', ''),
      );
    } finally {
      if (mounted) {
        setState(() => _saving = false);
      }
    }
  }

  void _openReset() {
    Navigator.push(
      context,
      MaterialPageRoute(
        builder: (context) => ResetPasswordScreen(
          email: _emailController.text.trim(),
          resetToken: _resetToken,
        ),
      ),
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Forgot password')),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(24),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            TextField(
              controller: _emailController,
              keyboardType: TextInputType.emailAddress,
              decoration: const InputDecoration(
                labelText: 'Email',
                border: OutlineInputBorder(),
              ),
            ),
            const SizedBox(height: 24),
            SizedBox(
              height: 48,
              child: FilledButton(
                onPressed: _saving ? null : _submit,
                child: Text(_saving ? 'Sending...' : 'Request reset token'),
              ),
            ),
            if (_resetToken != null) ...[
              const SizedBox(height: 24),
              const Text('Reset token'),
              const SizedBox(height: 8),
              SelectableText(_resetToken!),
            ],
            const SizedBox(height: 16),
            TextButton(
              onPressed: _openReset,
              child: const Text('Enter reset token'),
            ),
          ],
        ),
      ),
    );
  }
}
