namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2154 = Foo of Foo2153 | Bar

[<RequireQualifiedAccess>]
module Foo2154 =
    let foo: Foo2154 = Foo2154.Foo Foo2153.foo
