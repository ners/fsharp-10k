namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo263 = Foo of Foo262 | Bar

[<RequireQualifiedAccess>]
module Foo263 =
    let foo: Foo263 = Foo263.Foo Foo262.foo
