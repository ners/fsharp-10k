namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2304 = Foo of Foo2303 | Bar

[<RequireQualifiedAccess>]
module Foo2304 =
    let foo: Foo2304 = Foo2304.Foo Foo2303.foo
