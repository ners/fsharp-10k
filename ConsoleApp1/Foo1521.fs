namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1521 = Foo of Foo1520 | Bar

[<RequireQualifiedAccess>]
module Foo1521 =
    let foo: Foo1521 = Foo1521.Foo Foo1520.foo
