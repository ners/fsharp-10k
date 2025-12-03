namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4494 = Foo of Foo4493 | Bar

[<RequireQualifiedAccess>]
module Foo4494 =
    let foo: Foo4494 = Foo4494.Foo Foo4493.foo
