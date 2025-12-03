namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5185 = Foo of Foo5184 | Bar

[<RequireQualifiedAccess>]
module Foo5185 =
    let foo: Foo5185 = Foo5185.Foo Foo5184.foo
