#!/usr/bin/env node

import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const PHASE_PROGRESSION = {
  1: {
    name: 'phase-1-acquisition',
    description: 'Document Acquisition',
    nextPhase: 2,
    requiredOutputs: ['acquisition-log.md'],
    readinessChecks: ['All sources attempted', 'Log generated', 'Metadata complete']
  },
  2: {
    name: 'phase-2-notebooklm',
    description: 'NotebookLM Instructions',
    nextPhase: 3,
    requiredOutputs: ['synthesis-report.md'],
    readinessChecks: ['NotebookLMs created', 'Synthesis completed', 'Report generated']
  },
  3: {
    name: 'phase-3-specialists',
    description: 'Specialist Agent Guides',
    nextPhase: 4,
    requiredOutputs: ['implementation-plan.md', 'agent-guides'],
    readinessChecks: ['Agents designed', 'Tools mapped', 'Implementation plan ready']
  },
  4: {
    name: 'phase-4-integration',
    description: 'Integration Configuration',
    nextPhase: null,
    requiredOutputs: ['final-report.md'],
    readinessChecks: ['Workflows tested', 'Integration verified', 'Documentation complete']
  }
};

function getProjectRoot() {
  return path.resolve(__dirname, '..');
}

function getPhasePath(phaseNumber) {
  const config = PHASE_PROGRESSION[phaseNumber];
  if (!config) {
    throw new Error(`Invalid phase number: ${phaseNumber}. Valid phases: 1-4`);
  }
  return path.join(getProjectRoot(), config.name);
}

function checkFileExists(filePath) {
  return fs.existsSync(filePath);
}

function checkOutputExists(phaseNumber, outputName) {
  const phasePath = getPhasePath(phaseNumber);
  const outputPath = path.join(phasePath, 'outputs', outputName);
  return checkFileExists(outputPath);
}

function validatePhaseReadiness(phaseNumber) {
  const config = PHASE_PROGRESSION[phaseNumber];
  const phasePath = getPhasePath(phaseNumber);

  if (!checkFileExists(phasePath)) {
    return {
      ready: false,
      errors: [`Phase ${phaseNumber} directory not found`],
      missingOutputs: config.requiredOutputs
    };
  }

  const missingOutputs = [];
  const foundOutputs = [];

  for (const output of config.requiredOutputs) {
    const outputPath = path.join(phasePath, 'outputs', output);
    if (checkFileExists(outputPath)) {
      foundOutputs.push(output);
    } else {
      missingOutputs.push(output);
    }
  }

  const ready = missingOutputs.length === 0;

  return {
    ready,
    phase: phaseNumber,
    phaseName: config.description,
    foundOutputs,
    missingOutputs,
    readinessChecks: config.readinessChecks,
    errors: ready ? [] : [`Missing ${missingOutputs.length} required outputs`]
  };
}

function createPhaseTransitionLog(fromPhase, toPhase) {
  const projectRoot = getProjectRoot();
  const logsDir = path.join(projectRoot, 'logs');

  if (!fs.existsSync(logsDir)) {
    fs.mkdirSync(logsDir, { recursive: true });
  }

  const timestamp = new Date().toISOString();
  const transitionEntry = {
    timestamp,
    transition: `Phase ${fromPhase} → Phase ${toPhase}`,
    fromPhase,
    toPhase,
    fromPhaseName: PHASE_PROGRESSION[fromPhase].description,
    toPhaseName: PHASE_PROGRESSION[toPhase].description,
    status: 'promoted'
  };

  const logFile = path.join(logsDir, 'phase-transitions.log');
  const logLine = JSON.stringify(transitionEntry) + '\n';

  fs.appendFileSync(logFile, logLine);

  return transitionEntry;
}

function createPromotionSummary(fromPhase, toPhase) {
  const projectRoot = getProjectRoot();
  const summaryDir = path.join(projectRoot, 'logs');

  if (!fs.existsSync(summaryDir)) {
    fs.mkdirSync(summaryDir, { recursive: true });
  }

  const timestamp = new Date().toISOString();
  const summary = {
    timestamp,
    promotedAt: timestamp,
    fromPhase,
    toPhaseName: PHASE_PROGRESSION[toPhase].description,
    readinessSummary: validatePhaseReadiness(fromPhase),
    nextSteps: `Execute Phase ${toPhase}: ${PHASE_PROGRESSION[toPhase].description}`
  };

  const summaryFile = path.join(summaryDir, `promotion-${fromPhase}-to-${toPhase}.json`);

  try {
    fs.writeFileSync(summaryFile, JSON.stringify(summary, null, 2));
    return { success: true, file: summaryFile, data: summary };
  } catch (error) {
    return { success: false, error: error.message };
  }
}

function displayPhaseStatus(phaseNumber) {
  const readiness = validatePhaseReadiness(phaseNumber);
  const config = PHASE_PROGRESSION[phaseNumber];

  console.log('\n' + '='.repeat(60));
  console.log(`Phase ${phaseNumber}: ${config.description}`);
  console.log('='.repeat(60));

  console.log('\nReadiness Status:');
  console.log(`  Status: ${readiness.ready ? '✓ READY' : '✗ NOT READY'}`);

  if (readiness.foundOutputs && readiness.foundOutputs.length > 0) {
    console.log('\n  Found Outputs:');
    readiness.foundOutputs.forEach(output => console.log(`    ✓ ${output}`));
  }

  if (readiness.missingOutputs && readiness.missingOutputs.length > 0) {
    console.log('\n  Missing Outputs:');
    readiness.missingOutputs.forEach(output => console.log(`    ✗ ${output}`));
  }

  if (readiness.readinessChecks && readiness.readinessChecks.length > 0) {
    console.log('\n  Readiness Checklist:');
    readiness.readinessChecks.forEach(check => console.log(`    ⬜ ${check}`));
  }

  return readiness;
}

function main() {
  const args = process.argv.slice(2);

  if (args.length === 0) {
    console.log('Usage: promote-to-next-phase.js <phase-number> [--force] [--verify-only]');
    console.log('\nPhase progression:');
    Object.entries(PHASE_PROGRESSION).forEach(([num, config]) => {
      if (config.nextPhase) {
        console.log(`  ${num}. ${config.description} → Phase ${config.nextPhase}`);
      } else {
        console.log(`  ${num}. ${config.description} (final phase)`);
      }
    });
    process.exit(0);
  }

  const phaseNumber = parseInt(args[0], 10);
  const force = args.includes('--force');
  const verifyOnly = args.includes('--verify-only');

  try {
    if (!PHASE_PROGRESSION[phaseNumber]) {
      throw new Error(`Invalid phase number: ${phaseNumber}. Valid phases: 1-4`);
    }

    const config = PHASE_PROGRESSION[phaseNumber];
    if (!config.nextPhase) {
      console.error(`Error: Phase ${phaseNumber} is the final phase. No next phase to promote to.`);
      process.exit(1);
    }

    const readiness = displayPhaseStatus(phaseNumber);

    if (!readiness.ready && !force) {
      console.log('\n' + '='.repeat(60));
      console.log('Promotion Blocked');
      console.log('='.repeat(60));
      console.log('\nCannot promote to next phase until requirements are met.');
      console.log('Use --force to override (not recommended).');
      process.exit(1);
    }

    if (force && !readiness.ready) {
      console.log('\n⚠️  Warning: Forcing promotion despite missing outputs.');
    }

    if (verifyOnly) {
      console.log('\n' + '='.repeat(60));
      console.log('Verification Complete (--verify-only mode)');
      console.log('='.repeat(60) + '\n');
      process.exit(0);
    }

    console.log('\n' + '='.repeat(60));
    console.log('Phase Promotion');
    console.log('='.repeat(60));

    const fromPhase = phaseNumber;
    const toPhase = config.nextPhase;

    const transitionLog = createPhaseTransitionLog(fromPhase, toPhase);
    const summaryResult = createPromotionSummary(fromPhase, toPhase);

    if (!summaryResult.success) {
      throw new Error(`Failed to create promotion summary: ${summaryResult.error}`);
    }

    console.log(`\n✓ Successfully promoted from Phase ${fromPhase} to Phase ${toPhase}`);
    console.log(`\nTransition Details:`);
    console.log(`  From: ${transitionLog.fromPhaseName}`);
    console.log(`  To: ${transitionLog.toPhaseName}`);
    console.log(`  Timestamp: ${transitionLog.timestamp}`);
    console.log(`\nSummary saved to: ${summaryResult.file}`);

    console.log('\n' + '='.repeat(60));
    console.log(`Next Phase Ready: Phase ${toPhase} - ${PHASE_PROGRESSION[toPhase].description}`);
    console.log('='.repeat(60) + '\n');

  } catch (error) {
    console.error(`Error: ${error.message}`);
    process.exit(1);
  }
}

main();
