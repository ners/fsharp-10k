namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4645 = Foo of Foo4644 | Bar

[<RequireQualifiedAccess>]
module Foo4645 =
    let foo: Foo4645 = Foo4645.Foo Foo4644.foo
