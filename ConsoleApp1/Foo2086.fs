namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2086 = Foo of Foo2085 | Bar

[<RequireQualifiedAccess>]
module Foo2086 =
    let foo: Foo2086 = Foo2086.Foo Foo2085.foo
