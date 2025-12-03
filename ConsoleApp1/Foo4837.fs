namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4837 = Foo of Foo4836 | Bar

[<RequireQualifiedAccess>]
module Foo4837 =
    let foo: Foo4837 = Foo4837.Foo Foo4836.foo
