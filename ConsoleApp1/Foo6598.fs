namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6598 = Foo of Foo6597 | Bar

[<RequireQualifiedAccess>]
module Foo6598 =
    let foo: Foo6598 = Foo6598.Foo Foo6597.foo
