namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1676 = Foo of Foo1675 | Bar

[<RequireQualifiedAccess>]
module Foo1676 =
    let foo: Foo1676 = Foo1676.Foo Foo1675.foo
