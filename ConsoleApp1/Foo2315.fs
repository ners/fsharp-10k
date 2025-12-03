namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2315 = Foo of Foo2314 | Bar

[<RequireQualifiedAccess>]
module Foo2315 =
    let foo: Foo2315 = Foo2315.Foo Foo2314.foo
