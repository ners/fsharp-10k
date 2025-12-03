namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4662 = Foo of Foo4661 | Bar

[<RequireQualifiedAccess>]
module Foo4662 =
    let foo: Foo4662 = Foo4662.Foo Foo4661.foo
