namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo76 = Foo of Foo75 | Bar

[<RequireQualifiedAccess>]
module Foo76 =
    let foo: Foo76 = Foo76.Foo Foo75.foo
