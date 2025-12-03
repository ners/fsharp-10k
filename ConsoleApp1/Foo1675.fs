namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1675 = Foo of Foo1674 | Bar

[<RequireQualifiedAccess>]
module Foo1675 =
    let foo: Foo1675 = Foo1675.Foo Foo1674.foo
