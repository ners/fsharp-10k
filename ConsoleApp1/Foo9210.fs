namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9210 = Foo of Foo9209 | Bar

[<RequireQualifiedAccess>]
module Foo9210 =
    let foo: Foo9210 = Foo9210.Foo Foo9209.foo
