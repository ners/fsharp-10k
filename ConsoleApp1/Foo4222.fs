namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4222 = Foo of Foo4221 | Bar

[<RequireQualifiedAccess>]
module Foo4222 =
    let foo: Foo4222 = Foo4222.Foo Foo4221.foo
