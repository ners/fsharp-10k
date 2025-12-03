namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2750 = Foo of Foo2749 | Bar

[<RequireQualifiedAccess>]
module Foo2750 =
    let foo: Foo2750 = Foo2750.Foo Foo2749.foo
