namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3850 = Foo of Foo3849 | Bar

[<RequireQualifiedAccess>]
module Foo3850 =
    let foo: Foo3850 = Foo3850.Foo Foo3849.foo
