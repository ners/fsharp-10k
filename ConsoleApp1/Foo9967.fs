namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9967 = Foo of Foo9966 | Bar

[<RequireQualifiedAccess>]
module Foo9967 =
    let foo: Foo9967 = Foo9967.Foo Foo9966.foo
