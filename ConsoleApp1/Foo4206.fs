namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4206 = Foo of Foo4205 | Bar

[<RequireQualifiedAccess>]
module Foo4206 =
    let foo: Foo4206 = Foo4206.Foo Foo4205.foo
