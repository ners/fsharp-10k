namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo26 = Foo of Foo25 | Bar

[<RequireQualifiedAccess>]
module Foo26 =
    let foo: Foo26 = Foo26.Foo Foo25.foo
