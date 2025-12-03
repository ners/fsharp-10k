namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3987 = Foo of Foo3986 | Bar

[<RequireQualifiedAccess>]
module Foo3987 =
    let foo: Foo3987 = Foo3987.Foo Foo3986.foo
