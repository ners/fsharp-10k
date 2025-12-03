namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6599 = Foo of Foo6598 | Bar

[<RequireQualifiedAccess>]
module Foo6599 =
    let foo: Foo6599 = Foo6599.Foo Foo6598.foo
