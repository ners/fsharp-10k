namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1854 = Foo of Foo1853 | Bar

[<RequireQualifiedAccess>]
module Foo1854 =
    let foo: Foo1854 = Foo1854.Foo Foo1853.foo
