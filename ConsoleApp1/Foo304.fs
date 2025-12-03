namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo304 = Foo of Foo303 | Bar

[<RequireQualifiedAccess>]
module Foo304 =
    let foo: Foo304 = Foo304.Foo Foo303.foo
