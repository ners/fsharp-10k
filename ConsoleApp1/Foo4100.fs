namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4100 = Foo of Foo4099 | Bar

[<RequireQualifiedAccess>]
module Foo4100 =
    let foo: Foo4100 = Foo4100.Foo Foo4099.foo
