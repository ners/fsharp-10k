namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4848 = Foo of Foo4847 | Bar

[<RequireQualifiedAccess>]
module Foo4848 =
    let foo: Foo4848 = Foo4848.Foo Foo4847.foo
