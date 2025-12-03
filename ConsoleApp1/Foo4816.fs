namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4816 = Foo of Foo4815 | Bar

[<RequireQualifiedAccess>]
module Foo4816 =
    let foo: Foo4816 = Foo4816.Foo Foo4815.foo
