namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3833 = Foo of Foo3832 | Bar

[<RequireQualifiedAccess>]
module Foo3833 =
    let foo: Foo3833 = Foo3833.Foo Foo3832.foo
