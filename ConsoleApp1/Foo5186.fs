namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5186 = Foo of Foo5185 | Bar

[<RequireQualifiedAccess>]
module Foo5186 =
    let foo: Foo5186 = Foo5186.Foo Foo5185.foo
