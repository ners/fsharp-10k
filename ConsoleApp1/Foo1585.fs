namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1585 = Foo of Foo1584 | Bar

[<RequireQualifiedAccess>]
module Foo1585 =
    let foo: Foo1585 = Foo1585.Foo Foo1584.foo
