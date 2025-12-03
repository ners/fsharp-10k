namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3336 = Foo of Foo3335 | Bar

[<RequireQualifiedAccess>]
module Foo3336 =
    let foo: Foo3336 = Foo3336.Foo Foo3335.foo
