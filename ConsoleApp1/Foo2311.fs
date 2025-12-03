namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2311 = Foo of Foo2310 | Bar

[<RequireQualifiedAccess>]
module Foo2311 =
    let foo: Foo2311 = Foo2311.Foo Foo2310.foo
