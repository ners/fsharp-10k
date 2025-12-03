namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4236 = Foo of Foo4235 | Bar

[<RequireQualifiedAccess>]
module Foo4236 =
    let foo: Foo4236 = Foo4236.Foo Foo4235.foo
