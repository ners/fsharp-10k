namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4338 = Foo of Foo4337 | Bar

[<RequireQualifiedAccess>]
module Foo4338 =
    let foo: Foo4338 = Foo4338.Foo Foo4337.foo
