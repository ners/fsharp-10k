namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3818 = Foo of Foo3817 | Bar

[<RequireQualifiedAccess>]
module Foo3818 =
    let foo: Foo3818 = Foo3818.Foo Foo3817.foo
