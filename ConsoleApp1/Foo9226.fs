namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9226 = Foo of Foo9225 | Bar

[<RequireQualifiedAccess>]
module Foo9226 =
    let foo: Foo9226 = Foo9226.Foo Foo9225.foo
