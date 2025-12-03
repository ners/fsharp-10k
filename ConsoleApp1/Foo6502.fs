namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6502 = Foo of Foo6501 | Bar

[<RequireQualifiedAccess>]
module Foo6502 =
    let foo: Foo6502 = Foo6502.Foo Foo6501.foo
