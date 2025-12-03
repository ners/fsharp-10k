namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3118 = Foo of Foo3117 | Bar

[<RequireQualifiedAccess>]
module Foo3118 =
    let foo: Foo3118 = Foo3118.Foo Foo3117.foo
