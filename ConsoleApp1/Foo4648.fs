namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4648 = Foo of Foo4647 | Bar

[<RequireQualifiedAccess>]
module Foo4648 =
    let foo: Foo4648 = Foo4648.Foo Foo4647.foo
