namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3797 = Foo of Foo3796 | Bar

[<RequireQualifiedAccess>]
module Foo3797 =
    let foo: Foo3797 = Foo3797.Foo Foo3796.foo
