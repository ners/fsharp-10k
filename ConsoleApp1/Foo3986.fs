namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3986 = Foo of Foo3985 | Bar

[<RequireQualifiedAccess>]
module Foo3986 =
    let foo: Foo3986 = Foo3986.Foo Foo3985.foo
