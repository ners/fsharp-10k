namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4646 = Foo of Foo4645 | Bar

[<RequireQualifiedAccess>]
module Foo4646 =
    let foo: Foo4646 = Foo4646.Foo Foo4645.foo
