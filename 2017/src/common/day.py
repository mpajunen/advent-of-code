import copy
import os
import re
import sys
import time


def read_input(day, char_split=False, splitter=None):
    def handle_value(raw):
        try:
            return int(raw)
        except ValueError:
            return raw

    def handle_line(raw):
        split = list(raw) if char_split else raw.split(splitter)
        processed = list(map(handle_value, split))

        return processed[0] if len(processed) == 1 else processed

    lines = list(map(handle_line, read_raw_input(day)))

    return lines[0] if len(lines) == 1 else lines


def read_raw_input(day):
    filename = os.path.join(os.path.dirname(__file__), '../../input/day{0}.txt'.format(day))
    with open(filename) as f:
        lines = f.read().splitlines()
    return lines


def process_list(values, check=lambda v: True, modify=lambda v: v):
    return list(map(modify, filter(check, values)))


def process_table(
        raw_rows,
        check=lambda cell: True,
        modify=lambda cell: cell,
        check_row=lambda row: True,
        modify_row=lambda row: row,
):
    rows = map(lambda cells: process_list(cells, check, modify), raw_rows)

    return process_list(rows, check_row, modify_row)


def read_answers(day):
    """
    Expected answers from `input/answers.txt`, where each line is `<day>: <part1> [<part2>]`,
    with `-` as a placeholder for an unknown answer.
    """
    filename = os.path.join(os.path.dirname(__file__), '../../input/answers.txt')
    if not os.path.exists(filename):
        return []
    with open(filename) as f:
        for line in f.read().splitlines():
            line_day, _, answers = line.partition(':')
            if line_day.strip() == str(day):
                return [None if a == '-' else a for a in answers.split()]
    return []


def get_day():
    match = re.search(r'day(\d+)\.py$', sys.argv[0])
    return int(match.group(1))


def solve_day(data, *solvers):
    """
    Run each solver on a copy of the data. A solver returning a tuple solves several parts at once.
    The results are checked against the answers recorded for the day of the running script.
    """
    answers = iter(read_answers(get_day()))

    for solve in solvers:
        solve_part(copy.copy(data), solve, answers)


def solve_part(data, solve, answers):
    start_time = time.time()
    result = solve(data)

    print('')
    print(result)
    print('  @ %f seconds' % (time.time() - start_time))

    for part_result in result if isinstance(result, tuple) else (result,):
        expected = next(answers, None)
        if expected is None:
            print('  no answer recorded')
        else:
            assert str(part_result) == expected, 'Expected "%s" but the result was "%s".' % (expected, part_result)
            print('  expected result')
