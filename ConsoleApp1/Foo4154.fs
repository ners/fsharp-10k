namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4154 = Foo of Foo4153 | Bar

[<RequireQualifiedAccess>]
module Foo4154 =
    let foo: Foo4154 = Foo4154.Foo Foo4153.foo
