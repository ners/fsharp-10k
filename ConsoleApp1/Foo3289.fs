namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3289 = Foo of Foo3288 | Bar

[<RequireQualifiedAccess>]
module Foo3289 =
    let foo: Foo3289 = Foo3289.Foo Foo3288.foo
