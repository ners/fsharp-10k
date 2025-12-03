namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6261 = Foo of Foo6260 | Bar

[<RequireQualifiedAccess>]
module Foo6261 =
    let foo: Foo6261 = Foo6261.Foo Foo6260.foo
