namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3755 = Foo of Foo3754 | Bar

[<RequireQualifiedAccess>]
module Foo3755 =
    let foo: Foo3755 = Foo3755.Foo Foo3754.foo
