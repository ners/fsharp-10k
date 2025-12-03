namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9267 = Foo of Foo9266 | Bar

[<RequireQualifiedAccess>]
module Foo9267 =
    let foo: Foo9267 = Foo9267.Foo Foo9266.foo
