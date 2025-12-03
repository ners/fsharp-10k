namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4221 = Foo of Foo4220 | Bar

[<RequireQualifiedAccess>]
module Foo4221 =
    let foo: Foo4221 = Foo4221.Foo Foo4220.foo
