namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2265 = Foo of Foo2264 | Bar

[<RequireQualifiedAccess>]
module Foo2265 =
    let foo: Foo2265 = Foo2265.Foo Foo2264.foo
