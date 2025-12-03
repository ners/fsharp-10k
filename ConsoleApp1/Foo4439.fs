namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4439 = Foo of Foo4438 | Bar

[<RequireQualifiedAccess>]
module Foo4439 =
    let foo: Foo4439 = Foo4439.Foo Foo4438.foo
