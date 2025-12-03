namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9115 = Foo of Foo9114 | Bar

[<RequireQualifiedAccess>]
module Foo9115 =
    let foo: Foo9115 = Foo9115.Foo Foo9114.foo
