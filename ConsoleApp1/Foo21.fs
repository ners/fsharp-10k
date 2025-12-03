namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo21 = Foo of Foo20 | Bar

[<RequireQualifiedAccess>]
module Foo21 =
    let foo: Foo21 = Foo21.Foo Foo20.foo
