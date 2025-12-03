namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4297 = Foo of Foo4296 | Bar

[<RequireQualifiedAccess>]
module Foo4297 =
    let foo: Foo4297 = Foo4297.Foo Foo4296.foo
