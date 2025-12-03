namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo483 = Foo of Foo482 | Bar

[<RequireQualifiedAccess>]
module Foo483 =
    let foo: Foo483 = Foo483.Foo Foo482.foo
