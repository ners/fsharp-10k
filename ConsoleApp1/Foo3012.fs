namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3012 = Foo of Foo3011 | Bar

[<RequireQualifiedAccess>]
module Foo3012 =
    let foo: Foo3012 = Foo3012.Foo Foo3011.foo
