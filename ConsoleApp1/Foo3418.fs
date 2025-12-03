namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3418 = Foo of Foo3417 | Bar

[<RequireQualifiedAccess>]
module Foo3418 =
    let foo: Foo3418 = Foo3418.Foo Foo3417.foo
