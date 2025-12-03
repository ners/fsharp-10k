namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9012 = Foo of Foo9011 | Bar

[<RequireQualifiedAccess>]
module Foo9012 =
    let foo: Foo9012 = Foo9012.Foo Foo9011.foo
