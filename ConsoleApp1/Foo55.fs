namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo55 = Foo of Foo54 | Bar

[<RequireQualifiedAccess>]
module Foo55 =
    let foo: Foo55 = Foo55.Foo Foo54.foo
