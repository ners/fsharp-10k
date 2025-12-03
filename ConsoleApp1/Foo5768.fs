namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5768 = Foo of Foo5767 | Bar

[<RequireQualifiedAccess>]
module Foo5768 =
    let foo: Foo5768 = Foo5768.Foo Foo5767.foo
