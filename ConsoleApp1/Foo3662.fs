namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3662 = Foo of Foo3661 | Bar

[<RequireQualifiedAccess>]
module Foo3662 =
    let foo: Foo3662 = Foo3662.Foo Foo3661.foo
