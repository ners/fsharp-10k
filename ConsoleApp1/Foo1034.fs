namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1034 = Foo of Foo1033 | Bar

[<RequireQualifiedAccess>]
module Foo1034 =
    let foo: Foo1034 = Foo1034.Foo Foo1033.foo
