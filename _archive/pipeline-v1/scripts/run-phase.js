#!/usr/bin/env node

import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const PHASES = {
  1: {
    name: 'phase-1-acquisition',
    description: 'Document Acquisition',
    agentFile: 'agent.md',
    configFile: 'sources.yaml'
  },
  2: {
    name: 'phase-2-notebooklm',
    description: 'NotebookLM Instructions',
    agentFile: 'agent.md',
    configFile: 'config.yaml'
  },
  3: {
    name: 'phase-3-specialists',
    description: 'Specialist Agent Guides',
    agentFile: 'agent.md',
    configFile: 'agents.yaml'
  },
  4: {
    name: 'phase-4-integration',
    description: 'Integration Configuration',
    agentFile: 'agent.md',
    configFile: 'config.yaml'
  }
};

function getProjectRoot() {
  return path.resolve(__dirname, '..');
}

function getPhasePath(phaseNumber) {
  const projectRoot = getProjectRoot();
  const phaseDir = PHASES[phaseNumber];
  if (!phaseDir) {
    throw new Error(`Invalid phase number: ${phaseNumber}. Valid phases: 1-4`);
  }
  return path.join(projectRoot, phaseDir.name);
}

function validatePhase(phaseNumber) {
  const phasePath = getPhasePath(phaseNumber);
  const phaseConfig = PHASES[phaseNumber];

  if (!fs.existsSync(phasePath)) {
    throw new Error(`Phase ${phaseNumber} directory not found: ${phasePath}`);
  }

  const agentPath = path.join(phasePath, phaseConfig.agentFile);
  if (!fs.existsSync(agentPath)) {
    throw new Error(`Agent file not found for phase ${phaseNumber}: ${agentPath}`);
  }

  const configPath = path.join(phasePath, phaseConfig.configFile);
  if (!fs.existsSync(configPath)) {
    throw new Error(`Configuration file not found for phase ${phaseNumber}: ${configPath}`);
  }

  return {
    valid: true,
    phasePath,
    agentPath,
    configPath
  };
}

function loadPhaseConfig(phaseNumber) {
  const validation = validatePhase(phaseNumber);

  try {
    const configContent = fs.readFileSync(validation.configPath, 'utf8');
    return {
      success: true,
      phase: phaseNumber,
      phaseInfo: PHASES[phaseNumber],
      config: configContent,
      paths: validation
    };
  } catch (error) {
    return {
      success: false,
      error: `Failed to load configuration: ${error.message}`
    };
  }
}

function loadPhaseAgent(phaseNumber) {
  const validation = validatePhase(phaseNumber);

  try {
    const agentContent = fs.readFileSync(validation.agentPath, 'utf8');
    return {
      success: true,
      phase: phaseNumber,
      phaseInfo: PHASES[phaseNumber],
      agent: agentContent,
      paths: validation
    };
  } catch (error) {
    return {
      success: false,
      error: `Failed to load agent guide: ${error.message}`
    };
  }
}

function logPhaseExecution(phaseNumber, result) {
  const projectRoot = getProjectRoot();
  const logsDir = path.join(projectRoot, 'logs');

  if (!fs.existsSync(logsDir)) {
    fs.mkdirSync(logsDir, { recursive: true });
  }

  const timestamp = new Date().toISOString();
  const logEntry = {
    timestamp,
    phase: phaseNumber,
    phaseName: PHASES[phaseNumber].name,
    description: PHASES[phaseNumber].description,
    status: result.success ? 'loaded' : 'error',
    details: result.error || 'Phase configuration and agent guide loaded successfully'
  };

  const logFile = path.join(logsDir, 'phase-execution.log');
  const logLine = JSON.stringify(logEntry) + '\n';

  fs.appendFileSync(logFile, logLine);

  return logEntry;
}

function displayPhaseInfo(phaseNumber) {
  const phaseConfig = PHASES[phaseNumber];
  console.log('\n' + '='.repeat(60));
  console.log(`Phase ${phaseNumber}: ${phaseConfig.description}`);
  console.log('='.repeat(60));

  const validation = validatePhase(phaseNumber);
  console.log(`\nPhase Directory: ${validation.phasePath}`);
  console.log(`Agent Guide: ${validation.agentPath}`);
  console.log(`Configuration: ${validation.configPath}`);
}

function main() {
  const args = process.argv.slice(2);

  if (args.length === 0) {
    console.log('Usage: run-phase.js <phase-number> [--show-agent] [--show-config]');
    console.log('\nAvailable phases:');
    Object.entries(PHASES).forEach(([num, config]) => {
      console.log(`  ${num}. ${config.description}`);
    });
    process.exit(0);
  }

  const phaseNumber = parseInt(args[0], 10);
  const showAgent = args.includes('--show-agent');
  const showConfig = args.includes('--show-config');

  try {
    displayPhaseInfo(phaseNumber);

    const configResult = loadPhaseConfig(phaseNumber);
    if (!configResult.success) {
      console.error(`\nError loading configuration: ${configResult.error}`);
      process.exit(1);
    }

    const agentResult = loadPhaseAgent(phaseNumber);
    if (!agentResult.success) {
      console.error(`\nError loading agent guide: ${agentResult.error}`);
      process.exit(1);
    }

    const logEntry = logPhaseExecution(phaseNumber, configResult);
    console.log(`\nPhase loaded successfully at ${logEntry.timestamp}`);

    if (showAgent) {
      console.log('\n' + '='.repeat(60));
      console.log('Agent Guide:');
      console.log('='.repeat(60));
      console.log(agentResult.agent);
    }

    if (showConfig) {
      console.log('\n' + '='.repeat(60));
      console.log('Configuration:');
      console.log('='.repeat(60));
      console.log(configResult.config);
    }

    console.log('\n' + '='.repeat(60));
    console.log('Phase ready for execution');
    console.log('='.repeat(60) + '\n');

  } catch (error) {
    console.error(`Error: ${error.message}`);
    logPhaseExecution(phaseNumber, { success: false, error: error.message });
    process.exit(1);
  }
}

main();
