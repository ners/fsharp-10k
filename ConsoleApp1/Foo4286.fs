namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4286 = Foo of Foo4285 | Bar

[<RequireQualifiedAccess>]
module Foo4286 =
    let foo: Foo4286 = Foo4286.Foo Foo4285.foo
