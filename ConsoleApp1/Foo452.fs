namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo452 = Foo of Foo451 | Bar

[<RequireQualifiedAccess>]
module Foo452 =
    let foo: Foo452 = Foo452.Foo Foo451.foo
