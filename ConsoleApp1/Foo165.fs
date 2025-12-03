namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo165 = Foo of Foo164 | Bar

[<RequireQualifiedAccess>]
module Foo165 =
    let foo: Foo165 = Foo165.Foo Foo164.foo
