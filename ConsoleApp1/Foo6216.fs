namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6216 = Foo of Foo6215 | Bar

[<RequireQualifiedAccess>]
module Foo6216 =
    let foo: Foo6216 = Foo6216.Foo Foo6215.foo
