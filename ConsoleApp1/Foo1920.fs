namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1920 = Foo of Foo1919 | Bar

[<RequireQualifiedAccess>]
module Foo1920 =
    let foo: Foo1920 = Foo1920.Foo Foo1919.foo
