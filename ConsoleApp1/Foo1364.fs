namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1364 = Foo of Foo1363 | Bar

[<RequireQualifiedAccess>]
module Foo1364 =
    let foo: Foo1364 = Foo1364.Foo Foo1363.foo
