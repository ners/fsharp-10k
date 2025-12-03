namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5750 = Foo of Foo5749 | Bar

[<RequireQualifiedAccess>]
module Foo5750 =
    let foo: Foo5750 = Foo5750.Foo Foo5749.foo
