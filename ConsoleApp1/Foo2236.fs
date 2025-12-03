namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2236 = Foo of Foo2235 | Bar

[<RequireQualifiedAccess>]
module Foo2236 =
    let foo: Foo2236 = Foo2236.Foo Foo2235.foo
