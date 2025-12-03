namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3247 = Foo of Foo3246 | Bar

[<RequireQualifiedAccess>]
module Foo3247 =
    let foo: Foo3247 = Foo3247.Foo Foo3246.foo
