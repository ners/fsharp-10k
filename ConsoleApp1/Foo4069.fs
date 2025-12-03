namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4069 = Foo of Foo4068 | Bar

[<RequireQualifiedAccess>]
module Foo4069 =
    let foo: Foo4069 = Foo4069.Foo Foo4068.foo
