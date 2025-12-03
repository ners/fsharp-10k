namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4298 = Foo of Foo4297 | Bar

[<RequireQualifiedAccess>]
module Foo4298 =
    let foo: Foo4298 = Foo4298.Foo Foo4297.foo
