namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4627 = Foo of Foo4626 | Bar

[<RequireQualifiedAccess>]
module Foo4627 =
    let foo: Foo4627 = Foo4627.Foo Foo4626.foo
