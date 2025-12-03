namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3837 = Foo of Foo3836 | Bar

[<RequireQualifiedAccess>]
module Foo3837 =
    let foo: Foo3837 = Foo3837.Foo Foo3836.foo
