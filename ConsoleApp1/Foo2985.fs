namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2985 = Foo of Foo2984 | Bar

[<RequireQualifiedAccess>]
module Foo2985 =
    let foo: Foo2985 = Foo2985.Foo Foo2984.foo
