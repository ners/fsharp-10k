namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4661 = Foo of Foo4660 | Bar

[<RequireQualifiedAccess>]
module Foo4661 =
    let foo: Foo4661 = Foo4661.Foo Foo4660.foo
