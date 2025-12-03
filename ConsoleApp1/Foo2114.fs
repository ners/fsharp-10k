namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2114 = Foo of Foo2113 | Bar

[<RequireQualifiedAccess>]
module Foo2114 =
    let foo: Foo2114 = Foo2114.Foo Foo2113.foo
