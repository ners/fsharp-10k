namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2972 = Foo of Foo2971 | Bar

[<RequireQualifiedAccess>]
module Foo2972 =
    let foo: Foo2972 = Foo2972.Foo Foo2971.foo
