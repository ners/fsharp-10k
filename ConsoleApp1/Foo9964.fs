namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9964 = Foo of Foo9963 | Bar

[<RequireQualifiedAccess>]
module Foo9964 =
    let foo: Foo9964 = Foo9964.Foo Foo9963.foo
