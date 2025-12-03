namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4491 = Foo of Foo4490 | Bar

[<RequireQualifiedAccess>]
module Foo4491 =
    let foo: Foo4491 = Foo4491.Foo Foo4490.foo
