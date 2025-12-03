namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2749 = Foo of Foo2748 | Bar

[<RequireQualifiedAccess>]
module Foo2749 =
    let foo: Foo2749 = Foo2749.Foo Foo2748.foo
