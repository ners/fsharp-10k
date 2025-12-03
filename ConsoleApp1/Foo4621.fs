namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4621 = Foo of Foo4620 | Bar

[<RequireQualifiedAccess>]
module Foo4621 =
    let foo: Foo4621 = Foo4621.Foo Foo4620.foo
