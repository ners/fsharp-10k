namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4153 = Foo of Foo4152 | Bar

[<RequireQualifiedAccess>]
module Foo4153 =
    let foo: Foo4153 = Foo4153.Foo Foo4152.foo
