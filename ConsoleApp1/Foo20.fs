namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo20 = Foo of Foo19 | Bar

[<RequireQualifiedAccess>]
module Foo20 =
    let foo: Foo20 = Foo20.Foo Foo19.foo
