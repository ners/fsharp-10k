namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4383 = Foo of Foo4382 | Bar

[<RequireQualifiedAccess>]
module Foo4383 =
    let foo: Foo4383 = Foo4383.Foo Foo4382.foo
