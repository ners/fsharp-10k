namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo131 = Foo of Foo130 | Bar

[<RequireQualifiedAccess>]
module Foo131 =
    let foo: Foo131 = Foo131.Foo Foo130.foo
