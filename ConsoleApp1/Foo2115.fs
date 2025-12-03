namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2115 = Foo of Foo2114 | Bar

[<RequireQualifiedAccess>]
module Foo2115 =
    let foo: Foo2115 = Foo2115.Foo Foo2114.foo
