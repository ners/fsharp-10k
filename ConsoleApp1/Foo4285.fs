namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4285 = Foo of Foo4284 | Bar

[<RequireQualifiedAccess>]
module Foo4285 =
    let foo: Foo4285 = Foo4285.Foo Foo4284.foo
