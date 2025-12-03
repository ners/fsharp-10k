namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6446 = Foo of Foo6445 | Bar

[<RequireQualifiedAccess>]
module Foo6446 =
    let foo: Foo6446 = Foo6446.Foo Foo6445.foo
