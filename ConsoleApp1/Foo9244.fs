namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9244 = Foo of Foo9243 | Bar

[<RequireQualifiedAccess>]
module Foo9244 =
    let foo: Foo9244 = Foo9244.Foo Foo9243.foo
