namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2081 = Foo of Foo2080 | Bar

[<RequireQualifiedAccess>]
module Foo2081 =
    let foo: Foo2081 = Foo2081.Foo Foo2080.foo
