namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo586 = Foo of Foo585 | Bar

[<RequireQualifiedAccess>]
module Foo586 =
    let foo: Foo586 = Foo586.Foo Foo585.foo
