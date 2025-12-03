namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9009 = Foo of Foo9008 | Bar

[<RequireQualifiedAccess>]
module Foo9009 =
    let foo: Foo9009 = Foo9009.Foo Foo9008.foo
