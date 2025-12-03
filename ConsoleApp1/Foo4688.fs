namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4688 = Foo of Foo4687 | Bar

[<RequireQualifiedAccess>]
module Foo4688 =
    let foo: Foo4688 = Foo4688.Foo Foo4687.foo
