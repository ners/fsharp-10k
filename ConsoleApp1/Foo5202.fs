namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5202 = Foo of Foo5201 | Bar

[<RequireQualifiedAccess>]
module Foo5202 =
    let foo: Foo5202 = Foo5202.Foo Foo5201.foo
