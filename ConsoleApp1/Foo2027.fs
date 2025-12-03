namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2027 = Foo of Foo2026 | Bar

[<RequireQualifiedAccess>]
module Foo2027 =
    let foo: Foo2027 = Foo2027.Foo Foo2026.foo
