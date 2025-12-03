namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4438 = Foo of Foo4437 | Bar

[<RequireQualifiedAccess>]
module Foo4438 =
    let foo: Foo4438 = Foo4438.Foo Foo4437.foo
