namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4307 = Foo of Foo4306 | Bar

[<RequireQualifiedAccess>]
module Foo4307 =
    let foo: Foo4307 = Foo4307.Foo Foo4306.foo
