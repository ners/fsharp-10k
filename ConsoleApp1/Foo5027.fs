namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5027 = Foo of Foo5026 | Bar

[<RequireQualifiedAccess>]
module Foo5027 =
    let foo: Foo5027 = Foo5027.Foo Foo5026.foo
