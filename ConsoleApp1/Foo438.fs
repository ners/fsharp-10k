namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo438 = Foo of Foo437 | Bar

[<RequireQualifiedAccess>]
module Foo438 =
    let foo: Foo438 = Foo438.Foo Foo437.foo
