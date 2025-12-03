namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo218 = Foo of Foo217 | Bar

[<RequireQualifiedAccess>]
module Foo218 =
    let foo: Foo218 = Foo218.Foo Foo217.foo
