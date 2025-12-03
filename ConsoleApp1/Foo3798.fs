namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3798 = Foo of Foo3797 | Bar

[<RequireQualifiedAccess>]
module Foo3798 =
    let foo: Foo3798 = Foo3798.Foo Foo3797.foo
