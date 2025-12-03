namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9251 = Foo of Foo9250 | Bar

[<RequireQualifiedAccess>]
module Foo9251 =
    let foo: Foo9251 = Foo9251.Foo Foo9250.foo
