namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6215 = Foo of Foo6214 | Bar

[<RequireQualifiedAccess>]
module Foo6215 =
    let foo: Foo6215 = Foo6215.Foo Foo6214.foo
