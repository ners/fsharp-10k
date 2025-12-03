namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4508 = Foo of Foo4507 | Bar

[<RequireQualifiedAccess>]
module Foo4508 =
    let foo: Foo4508 = Foo4508.Foo Foo4507.foo
