namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo170 = Foo of Foo169 | Bar

[<RequireQualifiedAccess>]
module Foo170 =
    let foo: Foo170 = Foo170.Foo Foo169.foo
