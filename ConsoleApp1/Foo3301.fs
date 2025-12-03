namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3301 = Foo of Foo3300 | Bar

[<RequireQualifiedAccess>]
module Foo3301 =
    let foo: Foo3301 = Foo3301.Foo Foo3300.foo
