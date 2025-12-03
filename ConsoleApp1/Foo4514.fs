namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4514 = Foo of Foo4513 | Bar

[<RequireQualifiedAccess>]
module Foo4514 =
    let foo: Foo4514 = Foo4514.Foo Foo4513.foo
