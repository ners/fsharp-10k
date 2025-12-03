namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3117 = Foo of Foo3116 | Bar

[<RequireQualifiedAccess>]
module Foo3117 =
    let foo: Foo3117 = Foo3117.Foo Foo3116.foo
