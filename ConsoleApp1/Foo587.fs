namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo587 = Foo of Foo586 | Bar

[<RequireQualifiedAccess>]
module Foo587 =
    let foo: Foo587 = Foo587.Foo Foo586.foo
