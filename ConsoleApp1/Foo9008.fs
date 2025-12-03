namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9008 = Foo of Foo9007 | Bar

[<RequireQualifiedAccess>]
module Foo9008 =
    let foo: Foo9008 = Foo9008.Foo Foo9007.foo
