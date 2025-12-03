namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo56 = Foo of Foo55 | Bar

[<RequireQualifiedAccess>]
module Foo56 =
    let foo: Foo56 = Foo56.Foo Foo55.foo
