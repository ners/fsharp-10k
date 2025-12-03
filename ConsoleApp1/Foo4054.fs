namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4054 = Foo of Foo4053 | Bar

[<RequireQualifiedAccess>]
module Foo4054 =
    let foo: Foo4054 = Foo4054.Foo Foo4053.foo
