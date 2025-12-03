namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4497 = Foo of Foo4496 | Bar

[<RequireQualifiedAccess>]
module Foo4497 =
    let foo: Foo4497 = Foo4497.Foo Foo4496.foo
