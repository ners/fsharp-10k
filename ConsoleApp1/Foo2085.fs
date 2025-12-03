namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2085 = Foo of Foo2084 | Bar

[<RequireQualifiedAccess>]
module Foo2085 =
    let foo: Foo2085 = Foo2085.Foo Foo2084.foo
