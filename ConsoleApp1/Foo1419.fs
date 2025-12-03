namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1419 = Foo of Foo1418 | Bar

[<RequireQualifiedAccess>]
module Foo1419 =
    let foo: Foo1419 = Foo1419.Foo Foo1418.foo
