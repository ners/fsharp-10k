namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9228 = Foo of Foo9227 | Bar

[<RequireQualifiedAccess>]
module Foo9228 =
    let foo: Foo9228 = Foo9228.Foo Foo9227.foo
