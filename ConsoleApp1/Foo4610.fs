namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4610 = Foo of Foo4609 | Bar

[<RequireQualifiedAccess>]
module Foo4610 =
    let foo: Foo4610 = Foo4610.Foo Foo4609.foo
