import 'package:flutter/material.dart';
import 'package:flutter_embed_unity/flutter_embed_unity.dart';

void main() {
  runApp(const A1App());
}

class A1App extends StatelessWidget {
  const A1App({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      debugShowCheckedModeBanner: false,
      title: 'A1 Flutter Unity Embed',
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(seedColor: Colors.teal),
        useMaterial3: true,
      ),
      home: const A1UnityPage(),
    );
  }
}

class A1UnityPage extends StatefulWidget {
  const A1UnityPage({super.key});

  @override
  State<A1UnityPage> createState() => _A1UnityPageState();
}

class _A1UnityPageState extends State<A1UnityPage> {
  static const _bridgeObject = 'A1Bridge';
  static const _bridgeMethod = 'ReceiveFromFlutter';

  String _lastEvent = 'waiting for Unity...';
  String _lastCommand = 'none';

  void _sendCommand(String command) {
    setState(() {
      _lastCommand = command;
    });
    sendToUnity(_bridgeObject, _bridgeMethod, command);
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return Scaffold(
      appBar: AppBar(title: const Text('A1 Flutter Unity Embed')),
      body: SafeArea(
        child: Column(
          children: [
            Expanded(
              flex: 3,
              child: DecoratedBox(
                decoration: const BoxDecoration(color: Colors.black),
                child: EmbedUnity(
                  onMessageFromUnity: (message) {
                    setState(() {
                      _lastEvent = message;
                    });
                  },
                ),
              ),
            ),
            Padding(
              padding: const EdgeInsets.all(12),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  Wrap(
                    spacing: 8,
                    runSpacing: 8,
                    children: [
                      FilledButton(
                        onPressed: () => resumeUnity(),
                        child: const Text('Load/Resume'),
                      ),
                      FilledButton.tonal(
                        onPressed: () => _sendCommand('ping'),
                        child: const Text('Send Ping'),
                      ),
                      FilledButton.tonal(
                        onPressed: () => _sendCommand('changeColor'),
                        child: const Text('Change Color'),
                      ),
                      FilledButton.tonal(
                        onPressed: () => _sendCommand('rotate'),
                        child: const Text('Rotate'),
                      ),
                    ],
                  ),
                  const SizedBox(height: 12),
                  Text(
                    'lastCommand: $_lastCommand',
                    style: theme.textTheme.bodyMedium,
                  ),
                  const SizedBox(height: 4),
                  Text(
                    'lastEvent: $_lastEvent',
                    style: theme.textTheme.bodyMedium,
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}
