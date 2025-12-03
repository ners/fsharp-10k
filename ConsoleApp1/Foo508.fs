namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo508 = Foo of Foo507 | Bar

[<RequireQualifiedAccess>]
module Foo508 =
    let foo: Foo508 = Foo508.Foo Foo507.foo
