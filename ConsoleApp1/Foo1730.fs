namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1730 = Foo of Foo1729 | Bar

[<RequireQualifiedAccess>]
module Foo1730 =
    let foo: Foo1730 = Foo1730.Foo Foo1729.foo
