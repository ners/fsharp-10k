namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4369 = Foo of Foo4368 | Bar

[<RequireQualifiedAccess>]
module Foo4369 =
    let foo: Foo4369 = Foo4369.Foo Foo4368.foo
