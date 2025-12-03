namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4290 = Foo of Foo4289 | Bar

[<RequireQualifiedAccess>]
module Foo4290 =
    let foo: Foo4290 = Foo4290.Foo Foo4289.foo
