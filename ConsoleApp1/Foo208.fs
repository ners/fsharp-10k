namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo208 = Foo of Foo207 | Bar

[<RequireQualifiedAccess>]
module Foo208 =
    let foo: Foo208 = Foo208.Foo Foo207.foo
