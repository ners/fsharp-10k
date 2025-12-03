namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1490 = Foo of Foo1489 | Bar

[<RequireQualifiedAccess>]
module Foo1490 =
    let foo: Foo1490 = Foo1490.Foo Foo1489.foo
