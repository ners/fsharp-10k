namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4092 = Foo of Foo4091 | Bar

[<RequireQualifiedAccess>]
module Foo4092 =
    let foo: Foo4092 = Foo4092.Foo Foo4091.foo
