namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4181 = Foo of Foo4180 | Bar

[<RequireQualifiedAccess>]
module Foo4181 =
    let foo: Foo4181 = Foo4181.Foo Foo4180.foo
