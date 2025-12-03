namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4821 = Foo of Foo4820 | Bar

[<RequireQualifiedAccess>]
module Foo4821 =
    let foo: Foo4821 = Foo4821.Foo Foo4820.foo
