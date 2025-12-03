namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4300 = Foo of Foo4299 | Bar

[<RequireQualifiedAccess>]
module Foo4300 =
    let foo: Foo4300 = Foo4300.Foo Foo4299.foo
