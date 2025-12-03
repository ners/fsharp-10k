namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo474 = Foo of Foo473 | Bar

[<RequireQualifiedAccess>]
module Foo474 =
    let foo: Foo474 = Foo474.Foo Foo473.foo
