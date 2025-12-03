namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4526 = Foo of Foo4525 | Bar

[<RequireQualifiedAccess>]
module Foo4526 =
    let foo: Foo4526 = Foo4526.Foo Foo4525.foo
