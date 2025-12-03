namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4233 = Foo of Foo4232 | Bar

[<RequireQualifiedAccess>]
module Foo4233 =
    let foo: Foo4233 = Foo4233.Foo Foo4232.foo
