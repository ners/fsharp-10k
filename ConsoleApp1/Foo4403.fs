namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4403 = Foo of Foo4402 | Bar

[<RequireQualifiedAccess>]
module Foo4403 =
    let foo: Foo4403 = Foo4403.Foo Foo4402.foo
