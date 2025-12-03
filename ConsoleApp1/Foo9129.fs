namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9129 = Foo of Foo9128 | Bar

[<RequireQualifiedAccess>]
module Foo9129 =
    let foo: Foo9129 = Foo9129.Foo Foo9128.foo
