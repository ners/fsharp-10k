namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo381 = Foo of Foo380 | Bar

[<RequireQualifiedAccess>]
module Foo381 =
    let foo: Foo381 = Foo381.Foo Foo380.foo
