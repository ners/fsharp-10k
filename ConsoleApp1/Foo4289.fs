namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4289 = Foo of Foo4288 | Bar

[<RequireQualifiedAccess>]
module Foo4289 =
    let foo: Foo4289 = Foo4289.Foo Foo4288.foo
