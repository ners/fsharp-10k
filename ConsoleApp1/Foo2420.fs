namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2420 = Foo of Foo2419 | Bar

[<RequireQualifiedAccess>]
module Foo2420 =
    let foo: Foo2420 = Foo2420.Foo Foo2419.foo
