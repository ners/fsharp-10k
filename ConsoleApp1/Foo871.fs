namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo871 = Foo of Foo870 | Bar

[<RequireQualifiedAccess>]
module Foo871 =
    let foo: Foo871 = Foo871.Foo Foo870.foo
