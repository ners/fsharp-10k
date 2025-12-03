namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4011 = Foo of Foo4010 | Bar

[<RequireQualifiedAccess>]
module Foo4011 =
    let foo: Foo4011 = Foo4011.Foo Foo4010.foo
