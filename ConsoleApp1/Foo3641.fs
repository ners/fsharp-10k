namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3641 = Foo of Foo3640 | Bar

[<RequireQualifiedAccess>]
module Foo3641 =
    let foo: Foo3641 = Foo3641.Foo Foo3640.foo
