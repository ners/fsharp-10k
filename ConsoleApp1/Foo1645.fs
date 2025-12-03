namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1645 = Foo of Foo1644 | Bar

[<RequireQualifiedAccess>]
module Foo1645 =
    let foo: Foo1645 = Foo1645.Foo Foo1644.foo
