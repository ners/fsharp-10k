namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9172 = Foo of Foo9171 | Bar

[<RequireQualifiedAccess>]
module Foo9172 =
    let foo: Foo9172 = Foo9172.Foo Foo9171.foo
