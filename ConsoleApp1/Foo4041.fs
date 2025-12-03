namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4041 = Foo of Foo4040 | Bar

[<RequireQualifiedAccess>]
module Foo4041 =
    let foo: Foo4041 = Foo4041.Foo Foo4040.foo
