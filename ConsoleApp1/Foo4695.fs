namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4695 = Foo of Foo4694 | Bar

[<RequireQualifiedAccess>]
module Foo4695 =
    let foo: Foo4695 = Foo4695.Foo Foo4694.foo
