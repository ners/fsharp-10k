namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2277 = Foo of Foo2276 | Bar

[<RequireQualifiedAccess>]
module Foo2277 =
    let foo: Foo2277 = Foo2277.Foo Foo2276.foo
