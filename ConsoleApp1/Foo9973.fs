namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9973 = Foo of Foo9972 | Bar

[<RequireQualifiedAccess>]
module Foo9973 =
    let foo: Foo9973 = Foo9973.Foo Foo9972.foo
