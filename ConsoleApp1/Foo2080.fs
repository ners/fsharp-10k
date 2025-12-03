namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2080 = Foo of Foo2079 | Bar

[<RequireQualifiedAccess>]
module Foo2080 =
    let foo: Foo2080 = Foo2080.Foo Foo2079.foo
