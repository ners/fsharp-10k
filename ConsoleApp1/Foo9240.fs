namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9240 = Foo of Foo9239 | Bar

[<RequireQualifiedAccess>]
module Foo9240 =
    let foo: Foo9240 = Foo9240.Foo Foo9239.foo
