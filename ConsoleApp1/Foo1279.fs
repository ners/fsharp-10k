namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1279 = Foo of Foo1278 | Bar

[<RequireQualifiedAccess>]
module Foo1279 =
    let foo: Foo1279 = Foo1279.Foo Foo1278.foo
