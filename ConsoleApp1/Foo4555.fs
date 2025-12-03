namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4555 = Foo of Foo4554 | Bar

[<RequireQualifiedAccess>]
module Foo4555 =
    let foo: Foo4555 = Foo4555.Foo Foo4554.foo
