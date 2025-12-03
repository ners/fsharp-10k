namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4978 = Foo of Foo4977 | Bar

[<RequireQualifiedAccess>]
module Foo4978 =
    let foo: Foo4978 = Foo4978.Foo Foo4977.foo
