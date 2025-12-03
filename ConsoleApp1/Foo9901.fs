namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9901 = Foo of Foo9900 | Bar

[<RequireQualifiedAccess>]
module Foo9901 =
    let foo: Foo9901 = Foo9901.Foo Foo9900.foo
