namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2237 = Foo of Foo2236 | Bar

[<RequireQualifiedAccess>]
module Foo2237 =
    let foo: Foo2237 = Foo2237.Foo Foo2236.foo
