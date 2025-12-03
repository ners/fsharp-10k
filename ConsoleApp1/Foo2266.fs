namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2266 = Foo of Foo2265 | Bar

[<RequireQualifiedAccess>]
module Foo2266 =
    let foo: Foo2266 = Foo2266.Foo Foo2265.foo
