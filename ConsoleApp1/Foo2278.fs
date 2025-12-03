namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2278 = Foo of Foo2277 | Bar

[<RequireQualifiedAccess>]
module Foo2278 =
    let foo: Foo2278 = Foo2278.Foo Foo2277.foo
