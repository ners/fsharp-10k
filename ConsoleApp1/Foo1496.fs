namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1496 = Foo of Foo1495 | Bar

[<RequireQualifiedAccess>]
module Foo1496 =
    let foo: Foo1496 = Foo1496.Foo Foo1495.foo
