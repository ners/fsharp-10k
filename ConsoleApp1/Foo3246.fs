namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3246 = Foo of Foo3245 | Bar

[<RequireQualifiedAccess>]
module Foo3246 =
    let foo: Foo3246 = Foo3246.Foo Foo3245.foo
