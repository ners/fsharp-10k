namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3871 = Foo of Foo3870 | Bar

[<RequireQualifiedAccess>]
module Foo3871 =
    let foo: Foo3871 = Foo3871.Foo Foo3870.foo
