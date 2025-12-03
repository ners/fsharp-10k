namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4516 = Foo of Foo4515 | Bar

[<RequireQualifiedAccess>]
module Foo4516 =
    let foo: Foo4516 = Foo4516.Foo Foo4515.foo
