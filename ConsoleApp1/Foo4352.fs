namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4352 = Foo of Foo4351 | Bar

[<RequireQualifiedAccess>]
module Foo4352 =
    let foo: Foo4352 = Foo4352.Foo Foo4351.foo
