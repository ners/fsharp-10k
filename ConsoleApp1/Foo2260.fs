namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2260 = Foo of Foo2259 | Bar

[<RequireQualifiedAccess>]
module Foo2260 =
    let foo: Foo2260 = Foo2260.Foo Foo2259.foo
