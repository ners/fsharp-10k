namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4834 = Foo of Foo4833 | Bar

[<RequireQualifiedAccess>]
module Foo4834 =
    let foo: Foo4834 = Foo4834.Foo Foo4833.foo
