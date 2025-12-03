namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1453 = Foo of Foo1452 | Bar

[<RequireQualifiedAccess>]
module Foo1453 =
    let foo: Foo1453 = Foo1453.Foo Foo1452.foo
