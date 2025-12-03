namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo839 = Foo of Foo838 | Bar

[<RequireQualifiedAccess>]
module Foo839 =
    let foo: Foo839 = Foo839.Foo Foo838.foo
