namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2376 = Foo of Foo2375 | Bar

[<RequireQualifiedAccess>]
module Foo2376 =
    let foo: Foo2376 = Foo2376.Foo Foo2375.foo
