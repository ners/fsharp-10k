namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo305 = Foo of Foo304 | Bar

[<RequireQualifiedAccess>]
module Foo305 =
    let foo: Foo305 = Foo305.Foo Foo304.foo
