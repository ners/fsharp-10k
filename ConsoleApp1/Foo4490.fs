namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4490 = Foo of Foo4489 | Bar

[<RequireQualifiedAccess>]
module Foo4490 =
    let foo: Foo4490 = Foo4490.Foo Foo4489.foo
