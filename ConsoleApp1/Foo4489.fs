namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4489 = Foo of Foo4488 | Bar

[<RequireQualifiedAccess>]
module Foo4489 =
    let foo: Foo4489 = Foo4489.Foo Foo4488.foo
