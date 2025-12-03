namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4157 = Foo of Foo4156 | Bar

[<RequireQualifiedAccess>]
module Foo4157 =
    let foo: Foo4157 = Foo4157.Foo Foo4156.foo
