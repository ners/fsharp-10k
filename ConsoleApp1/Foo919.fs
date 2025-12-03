namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo919 = Foo of Foo918 | Bar

[<RequireQualifiedAccess>]
module Foo919 =
    let foo: Foo919 = Foo919.Foo Foo918.foo
