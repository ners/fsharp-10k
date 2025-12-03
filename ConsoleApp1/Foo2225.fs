namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2225 = Foo of Foo2224 | Bar

[<RequireQualifiedAccess>]
module Foo2225 =
    let foo: Foo2225 = Foo2225.Foo Foo2224.foo
