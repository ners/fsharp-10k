namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4299 = Foo of Foo4298 | Bar

[<RequireQualifiedAccess>]
module Foo4299 =
    let foo: Foo4299 = Foo4299.Foo Foo4298.foo
