namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9275 = Foo of Foo9274 | Bar

[<RequireQualifiedAccess>]
module Foo9275 =
    let foo: Foo9275 = Foo9275.Foo Foo9274.foo
