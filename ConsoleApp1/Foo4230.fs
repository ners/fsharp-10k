namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4230 = Foo of Foo4229 | Bar

[<RequireQualifiedAccess>]
module Foo4230 =
    let foo: Foo4230 = Foo4230.Foo Foo4229.foo
