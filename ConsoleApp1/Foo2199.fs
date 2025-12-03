namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2199 = Foo of Foo2198 | Bar

[<RequireQualifiedAccess>]
module Foo2199 =
    let foo: Foo2199 = Foo2199.Foo Foo2198.foo
