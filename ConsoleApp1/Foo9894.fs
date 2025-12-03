namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9894 = Foo of Foo9893 | Bar

[<RequireQualifiedAccess>]
module Foo9894 =
    let foo: Foo9894 = Foo9894.Foo Foo9893.foo
