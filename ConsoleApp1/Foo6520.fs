namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6520 = Foo of Foo6519 | Bar

[<RequireQualifiedAccess>]
module Foo6520 =
    let foo: Foo6520 = Foo6520.Foo Foo6519.foo
