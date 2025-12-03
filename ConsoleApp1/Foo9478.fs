namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9478 = Foo of Foo9477 | Bar

[<RequireQualifiedAccess>]
module Foo9478 =
    let foo: Foo9478 = Foo9478.Foo Foo9477.foo
