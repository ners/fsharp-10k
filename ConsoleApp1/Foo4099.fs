namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4099 = Foo of Foo4098 | Bar

[<RequireQualifiedAccess>]
module Foo4099 =
    let foo: Foo4099 = Foo4099.Foo Foo4098.foo
