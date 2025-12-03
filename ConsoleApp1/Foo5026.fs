namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5026 = Foo of Foo5025 | Bar

[<RequireQualifiedAccess>]
module Foo5026 =
    let foo: Foo5026 = Foo5026.Foo Foo5025.foo
