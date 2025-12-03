namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo460 = Foo of Foo459 | Bar

[<RequireQualifiedAccess>]
module Foo460 =
    let foo: Foo460 = Foo460.Foo Foo459.foo
