namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo336 = Foo of Foo335 | Bar

[<RequireQualifiedAccess>]
module Foo336 =
    let foo: Foo336 = Foo336.Foo Foo335.foo
