namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4207 = Foo of Foo4206 | Bar

[<RequireQualifiedAccess>]
module Foo4207 =
    let foo: Foo4207 = Foo4207.Foo Foo4206.foo
