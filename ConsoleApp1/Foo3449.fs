namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3449 = Foo of Foo3448 | Bar

[<RequireQualifiedAccess>]
module Foo3449 =
    let foo: Foo3449 = Foo3449.Foo Foo3448.foo
