namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9173 = Foo of Foo9172 | Bar

[<RequireQualifiedAccess>]
module Foo9173 =
    let foo: Foo9173 = Foo9173.Foo Foo9172.foo
