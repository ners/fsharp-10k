namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4257 = Foo of Foo4256 | Bar

[<RequireQualifiedAccess>]
module Foo4257 =
    let foo: Foo4257 = Foo4257.Foo Foo4256.foo
