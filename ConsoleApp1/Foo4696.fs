namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4696 = Foo of Foo4695 | Bar

[<RequireQualifiedAccess>]
module Foo4696 =
    let foo: Foo4696 = Foo4696.Foo Foo4695.foo
