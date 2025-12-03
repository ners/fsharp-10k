namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4042 = Foo of Foo4041 | Bar

[<RequireQualifiedAccess>]
module Foo4042 =
    let foo: Foo4042 = Foo4042.Foo Foo4041.foo
