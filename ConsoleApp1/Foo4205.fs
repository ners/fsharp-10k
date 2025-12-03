namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4205 = Foo of Foo4204 | Bar

[<RequireQualifiedAccess>]
module Foo4205 =
    let foo: Foo4205 = Foo4205.Foo Foo4204.foo
