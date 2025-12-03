namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4820 = Foo of Foo4819 | Bar

[<RequireQualifiedAccess>]
module Foo4820 =
    let foo: Foo4820 = Foo4820.Foo Foo4819.foo
