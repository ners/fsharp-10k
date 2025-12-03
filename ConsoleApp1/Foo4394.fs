namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4394 = Foo of Foo4393 | Bar

[<RequireQualifiedAccess>]
module Foo4394 =
    let foo: Foo4394 = Foo4394.Foo Foo4393.foo
