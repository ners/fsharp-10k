namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4095 = Foo of Foo4094 | Bar

[<RequireQualifiedAccess>]
module Foo4095 =
    let foo: Foo4095 = Foo4095.Foo Foo4094.foo
