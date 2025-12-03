namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9225 = Foo of Foo9224 | Bar

[<RequireQualifiedAccess>]
module Foo9225 =
    let foo: Foo9225 = Foo9225.Foo Foo9224.foo
