namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo85 = Foo of Foo84 | Bar

[<RequireQualifiedAccess>]
module Foo85 =
    let foo: Foo85 = Foo85.Foo Foo84.foo
