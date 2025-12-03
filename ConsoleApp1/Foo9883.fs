namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9883 = Foo of Foo9882 | Bar

[<RequireQualifiedAccess>]
module Foo9883 =
    let foo: Foo9883 = Foo9883.Foo Foo9882.foo
