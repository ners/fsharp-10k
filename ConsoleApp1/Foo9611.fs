namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9611 = Foo of Foo9610 | Bar

[<RequireQualifiedAccess>]
module Foo9611 =
    let foo: Foo9611 = Foo9611.Foo Foo9610.foo
