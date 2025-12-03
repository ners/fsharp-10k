namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3919 = Foo of Foo3918 | Bar

[<RequireQualifiedAccess>]
module Foo3919 =
    let foo: Foo3919 = Foo3919.Foo Foo3918.foo
