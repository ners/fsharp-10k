namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9239 = Foo of Foo9238 | Bar

[<RequireQualifiedAccess>]
module Foo9239 =
    let foo: Foo9239 = Foo9239.Foo Foo9238.foo
