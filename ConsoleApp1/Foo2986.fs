namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2986 = Foo of Foo2985 | Bar

[<RequireQualifiedAccess>]
module Foo2986 =
    let foo: Foo2986 = Foo2986.Foo Foo2985.foo
