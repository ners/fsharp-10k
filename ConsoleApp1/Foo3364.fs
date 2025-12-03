namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3364 = Foo of Foo3363 | Bar

[<RequireQualifiedAccess>]
module Foo3364 =
    let foo: Foo3364 = Foo3364.Foo Foo3363.foo
