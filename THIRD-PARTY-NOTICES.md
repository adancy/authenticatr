# Third-Party Notices

Authenticatr is licensed under the Apache License, Version 2.0 (see `LICENSE`). It includes, or is distributed with, the third-party components listed below. Each component remains the property of its copyright holders and is used under the license shown.

| Component | Copyright | License |
|---|---|---|
| [AeroWizard](https://github.com/dahall/AeroWizard) | David Hall | MIT |
| [OtpSharp](https://www.nuget.org/packages/OtpSharp) | Devin Martin | MIT |
| [Base32](https://www.nuget.org/packages/Base32) | Devin Martin | MIT |
| [QRCoder](https://github.com/codebude/QRCoder) | Raffael Herrmann, Shane Krueger and contributors | MIT |
| [Microsoft.Data.Sqlite](https://github.com/dotnet/efcore) | .NET Foundation and Contributors | MIT |
| [System.Buffers, System.Memory, System.Numerics.Vectors, System.Runtime.CompilerServices.Unsafe](https://github.com/dotnet/runtime) | .NET Foundation and Contributors | MIT |
| [SQLitePCLRaw](https://github.com/ericsink/SQLitePCL.raw) | SourceGear, LLC | Apache 2.0 |
| [Topshelf](https://github.com/Topshelf/Topshelf) | Chris Patterson, Dru Sellers, Travis Smith et al. | Apache 2.0 |
| [SQLCipher](https://github.com/sqlcipher/sqlcipher) (`e_sqlcipher.dll`) | Zetetic, LLC | BSD 3-Clause |
| [SQLite](https://www.sqlite.org) (included in SQLCipher) | - | Public domain |

The installer is built with the [WiX Toolset](https://wixtoolset.org) (build-time only; WiX's standard installer dialogs are embedded in the MSI).

---

## MIT License

Applies to AeroWizard, OtpSharp, Base32, QRCoder, Microsoft.Data.Sqlite and the System.* packages listed above. The copyright notice for each is given in the table.

```
Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

## Apache License 2.0

Applies to SQLitePCLRaw and Topshelf. The full text is in `LICENSE`, and at <https://www.apache.org/licenses/LICENSE-2.0>.

## SQLCipher - BSD 3-Clause License

```
Copyright (c) 2008-2026, ZETETIC, LLC
All rights reserved.

Redistribution and use in source and binary forms, with or without
modification, are permitted provided that the following conditions are met:
    * Redistributions of source code must retain the above copyright
      notice, this list of conditions and the following disclaimer.
    * Redistributions in binary form must reproduce the above copyright
      notice, this list of conditions and the following disclaimer in the
      documentation and/or other materials provided with the distribution.
    * Neither the name of the ZETETIC LLC nor the
      names of its contributors may be used to endorse or promote products
      derived from this software without specific prior written permission.

THIS SOFTWARE IS PROVIDED BY ZETETIC LLC ''AS IS'' AND ANY
EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED
WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE ARE
DISCLAIMED. IN NO EVENT SHALL ZETETIC LLC BE LIABLE FOR ANY
DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR CONSEQUENTIAL DAMAGES
(INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR SERVICES;
LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND
ON ANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT
(INCLUDING NEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS
SOFTWARE, EVEN IF ADVISED OF THE POSSIBILITY OF SUCH DAMAGE.
```
