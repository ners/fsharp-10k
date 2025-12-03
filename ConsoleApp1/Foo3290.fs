namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3290 = Foo of Foo3289 | Bar

[<RequireQualifiedAccess>]
module Foo3290 =
    let foo: Foo3290 = Foo3290.Foo Foo3289.foo
