namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8364 = Foo of Foo8363 | Bar

[<RequireQualifiedAccess>]
module Foo8364 =
    let foo: Foo8364 = Foo8364.Foo Foo8363.foo
