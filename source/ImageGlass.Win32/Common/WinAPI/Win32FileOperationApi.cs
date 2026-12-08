/*
ImageGlass - A Fast, Seamless Photo Viewer
Copyright (C) 2010 - 2027 DUONG DIEU PHAP
Project homepage: https://imageglass.org

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using Windows.Win32;
using Windows.Win32.UI.Shell;

namespace ImageGlass.Win32.Common;

public static class Win32FileOperationApi
{
    /// <summary>
    /// Deletes or recycles a file through the shell with no UI; <see langword="false"/> if it was not removed.
    /// </summary>
    public static unsafe bool TryDeleteFileSilently(string filePath, bool moveToRecycleBin)
    {
        var flags = FILEOPERATION_FLAGS.FOF_SILENT
            | FILEOPERATION_FLAGS.FOF_NOCONFIRMATION
            | FILEOPERATION_FLAGS.FOF_NOERRORUI;
        if (moveToRecycleBin) flags |= FILEOPERATION_FLAGS.FOF_ALLOWUNDO;

        // pFrom is a list of paths closed by an empty one, so it needs a second terminator
        fixed (char* fromPtr = filePath + '\0')
        {
            var op = new SHFILEOPSTRUCTW
            {
                wFunc = PInvoke.FO_DELETE,
                pFrom = fromPtr,
                fFlags = (ushort)flags,
            };

            var result = PInvoke.SHFileOperation(ref op);

            // FOF_NOERRORUI turns a failure into a silent abort, which can still return 0
            return result == 0 && !op.fAnyOperationsAborted;
        }
    }

}
