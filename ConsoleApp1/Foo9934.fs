namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9934 = Foo of Foo9933 | Bar

[<RequireQualifiedAccess>]
module Foo9934 =
    let foo: Foo9934 = Foo9934.Foo Foo9933.foo
