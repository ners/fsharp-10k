namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4795 = Foo of Foo4794 | Bar

[<RequireQualifiedAccess>]
module Foo4795 =
    let foo: Foo4795 = Foo4795.Foo Foo4794.foo
