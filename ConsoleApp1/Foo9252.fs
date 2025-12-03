namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9252 = Foo of Foo9251 | Bar

[<RequireQualifiedAccess>]
module Foo9252 =
    let foo: Foo9252 = Foo9252.Foo Foo9251.foo
