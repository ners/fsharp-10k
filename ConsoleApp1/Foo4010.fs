namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4010 = Foo of Foo4009 | Bar

[<RequireQualifiedAccess>]
module Foo4010 =
    let foo: Foo4010 = Foo4010.Foo Foo4009.foo
