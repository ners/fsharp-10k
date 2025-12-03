namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2375 = Foo of Foo2374 | Bar

[<RequireQualifiedAccess>]
module Foo2375 =
    let foo: Foo2375 = Foo2375.Foo Foo2374.foo
