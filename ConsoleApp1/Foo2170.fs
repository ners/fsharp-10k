namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2170 = Foo of Foo2169 | Bar

[<RequireQualifiedAccess>]
module Foo2170 =
    let foo: Foo2170 = Foo2170.Foo Foo2169.foo
