#!/usr/bin/env node

import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const VALIDATION_RULES = {
  1: {
    name: 'phase-1-acquisition',
    requiredDirs: ['outputs', 'downloaders', 'scrapers'],
    requiredFiles: ['agent.md', 'sources.yaml'],
    outputChecks: {
      'outputs/raw-sources': ['official', 'community', 'examples'],
      'outputs/acquisition-log.md': null
    }
  },
  2: {
    name: 'phase-2-notebooklm',
    requiredDirs: ['outputs', 'prompts'],
    requiredFiles: ['agent.md', 'config.yaml'],
    outputChecks: {
      'outputs/notebooks': null,
      'outputs/synthesis-report.md': null
    }
  },
  3: {
    name: 'phase-3-specialists',
    requiredDirs: ['outputs', 'agents', 'tools'],
    requiredFiles: ['agent.md', 'agents.yaml'],
    outputChecks: {
      'outputs/agent-guides': null,
      'outputs/implementation-plan.md': null
    }
  },
  4: {
    name: 'phase-4-integration',
    requiredDirs: ['outputs', 'workflows', 'integrations'],
    requiredFiles: ['agent.md', 'config.yaml'],
    outputChecks: {
      'outputs/integration-summary.md': null,
      'outputs/final-report.md': null
    }
  }
};

function getProjectRoot() {
  return path.resolve(__dirname, '..');
}

function getPhasePath(phaseNumber) {
  const projectRoot = getProjectRoot();
  const rules = VALIDATION_RULES[phaseNumber];
  if (!rules) {
    throw new Error(`Invalid phase number: ${phaseNumber}. Valid phases: 1-4`);
  }
  return path.join(projectRoot, rules.name);
}

function checkDirectory(dirPath) {
  try {
    const stats = fs.statSync(dirPath);
    return {
      exists: true,
      isDirectory: stats.isDirectory(),
      readable: true
    };
  } catch (error) {
    return {
      exists: false,
      isDirectory: false,
      readable: false,
      error: error.message
    };
  }
}

function checkFile(filePath) {
  try {
    const stats = fs.statSync(filePath);
    return {
      exists: true,
      isFile: stats.isFile(),
      size: stats.size,
      readable: true,
      lastModified: new Date(stats.mtimeMs).toISOString()
    };
  } catch (error) {
    return {
      exists: false,
      isFile: false,
      size: 0,
      readable: false,
      error: error.message
    };
  }
}

function validatePhaseStructure(phaseNumber) {
  const phasePath = getPhasePath(phaseNumber);
  const rules = VALIDATION_RULES[phaseNumber];
  const results = {
    phase: phaseNumber,
    phaseName: rules.name,
    valid: true,
    errors: [],
    warnings: [],
    checks: {
      directories: {},
      files: {},
      outputs: {}
    }
  };

  if (!checkDirectory(phasePath).exists) {
    results.valid = false;
    results.errors.push(`Phase directory does not exist: ${phasePath}`);
    return results;
  }

  for (const dir of rules.requiredDirs) {
    const dirPath = path.join(phasePath, dir);
    const check = checkDirectory(dirPath);
    results.checks.directories[dir] = check;
    if (!check.exists) {
      results.valid = false;
      results.errors.push(`Required directory missing: ${dir}`);
    }
  }

  for (const file of rules.requiredFiles) {
    const filePath = path.join(phasePath, file);
    const check = checkFile(filePath);
    results.checks.files[file] = check;
    if (!check.exists) {
      results.valid = false;
      results.errors.push(`Required file missing: ${file}`);
    } else if (check.size === 0) {
      results.warnings.push(`File exists but is empty: ${file}`);
    }
  }

  for (const [outputPath, subdirs] of Object.entries(rules.outputChecks)) {
    const fullPath = path.join(phasePath, outputPath);
    const check = checkDirectory(fullPath) || checkFile(fullPath);

    if (!check.exists) {
      results.checks.outputs[outputPath] = { exists: false, status: 'missing' };
      results.warnings.push(`Output path does not exist: ${outputPath}`);
    } else if (subdirs && Array.isArray(subdirs)) {
      for (const subdir of subdirs) {
        const subdirPath = path.join(fullPath, subdir);
        const subcheck = checkDirectory(subdirPath);
        if (!subcheck.exists) {
          results.warnings.push(`Output subdirectory missing: ${outputPath}/${subdir}`);
        }
      }
      results.checks.outputs[outputPath] = { exists: true, status: 'valid' };
    } else {
      results.checks.outputs[outputPath] = { exists: true, status: 'valid' };
    }
  }

  return results;
}

function validateAllPhases() {
  const results = [];
  for (let phase = 1; phase <= 4; phase++) {
    try {
      results.push(validatePhaseStructure(phase));
    } catch (error) {
      results.push({
        phase,
        valid: false,
        errors: [error.message],
        warnings: []
      });
    }
  }
  return results;
}

function saveValidationReport(results, reportPath) {
  try {
    fs.writeFileSync(reportPath, JSON.stringify(results, null, 2));
    return true;
  } catch (error) {
    console.error(`Failed to save validation report: ${error.message}`);
    return false;
  }
}

function displayValidationResults(results, phaseNumber = null) {
  const phasesToCheck = phaseNumber ? [results.find(r => r.phase === phaseNumber)].filter(Boolean) : results;

  for (const result of phasesToCheck) {
    const status = result.valid ? '✓ PASS' : '✗ FAIL';
    console.log('\n' + '='.repeat(60));
    console.log(`Phase ${result.phase}: ${result.phaseName} - ${status}`);
    console.log('='.repeat(60));

    if (result.checks.directories && Object.keys(result.checks.directories).length > 0) {
      console.log('\nDirectories:');
      for (const [name, check] of Object.entries(result.checks.directories)) {
        const symbol = check.exists ? '✓' : '✗';
        console.log(`  ${symbol} ${name}`);
      }
    }

    if (result.checks.files && Object.keys(result.checks.files).length > 0) {
      console.log('\nFiles:');
      for (const [name, check] of Object.entries(result.checks.files)) {
        const symbol = check.exists ? '✓' : '✗';
        const sizeInfo = check.size ? ` (${check.size} bytes)` : '';
        console.log(`  ${symbol} ${name}${sizeInfo}`);
      }
    }

    if (result.checks.outputs && Object.keys(result.checks.outputs).length > 0) {
      console.log('\nOutputs:');
      for (const [name, check] of Object.entries(result.checks.outputs)) {
        const symbol = check.exists ? '✓' : '?';
        console.log(`  ${symbol} ${name} (${check.status})`);
      }
    }

    if (result.errors && result.errors.length > 0) {
      console.log('\nErrors:');
      result.errors.forEach(error => console.log(`  ✗ ${error}`));
    }

    if (result.warnings && result.warnings.length > 0) {
      console.log('\nWarnings:');
      result.warnings.forEach(warning => console.log(`  ⚠ ${warning}`));
    }
  }
}

function main() {
  const args = process.argv.slice(2);

  let phaseNumber = null;
  let saveReport = false;
  let reportPath = null;

  for (let i = 0; i < args.length; i++) {
    const arg = args[i];
    if (arg === '--phase') {
      phaseNumber = parseInt(args[++i], 10);
    } else if (arg === '--save-report') {
      saveReport = true;
      reportPath = args[++i] || path.join(getProjectRoot(), 'validation-report.json');
    } else if (!isNaN(parseInt(arg, 10))) {
      phaseNumber = parseInt(arg, 10);
    }
  }

  try {
    const results = phaseNumber ? [validatePhaseStructure(phaseNumber)] : validateAllPhases();

    displayValidationResults(results, phaseNumber);

    if (saveReport) {
      const success = saveValidationReport(results, reportPath);
      if (success) {
        console.log(`\nValidation report saved to: ${reportPath}`);
      }
    }

    const allValid = results.every(r => r.valid);
    const summary = {
      timestamp: new Date().toISOString(),
      totalPhases: results.length,
      validPhases: results.filter(r => r.valid).length,
      invalidPhases: results.filter(r => !r.valid).length,
      allValid
    };

    console.log('\n' + '='.repeat(60));
    console.log('Validation Summary');
    console.log('='.repeat(60));
    console.log(`Timestamp: ${summary.timestamp}`);
    console.log(`Valid phases: ${summary.validPhases}/${summary.totalPhases}`);
    console.log(`Overall status: ${summary.allValid ? '✓ ALL PHASES VALID' : '✗ SOME PHASES INVALID'}`);
    console.log('='.repeat(60) + '\n');

    process.exit(allValid ? 0 : 1);

  } catch (error) {
    console.error(`Validation error: ${error.message}`);
    process.exit(1);
  }
}

main();
