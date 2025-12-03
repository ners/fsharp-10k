namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9147 = Foo of Foo9146 | Bar

[<RequireQualifiedAccess>]
module Foo9147 =
    let foo: Foo9147 = Foo9147.Foo Foo9146.foo
