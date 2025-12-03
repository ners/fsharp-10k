namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4208 = Foo of Foo4207 | Bar

[<RequireQualifiedAccess>]
module Foo4208 =
    let foo: Foo4208 = Foo4208.Foo Foo4207.foo
