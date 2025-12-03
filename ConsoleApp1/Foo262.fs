namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo262 = Foo of Foo261 | Bar

[<RequireQualifiedAccess>]
module Foo262 =
    let foo: Foo262 = Foo262.Foo Foo261.foo
