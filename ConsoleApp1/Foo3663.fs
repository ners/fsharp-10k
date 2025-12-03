namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3663 = Foo of Foo3662 | Bar

[<RequireQualifiedAccess>]
module Foo3663 =
    let foo: Foo3663 = Foo3663.Foo Foo3662.foo
