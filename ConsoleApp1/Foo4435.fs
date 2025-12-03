namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4435 = Foo of Foo4434 | Bar

[<RequireQualifiedAccess>]
module Foo4435 =
    let foo: Foo4435 = Foo4435.Foo Foo4434.foo
