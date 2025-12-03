namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9209 = Foo of Foo9208 | Bar

[<RequireQualifiedAccess>]
module Foo9209 =
    let foo: Foo9209 = Foo9209.Foo Foo9208.foo
