namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo94 = Foo of Foo93 | Bar

[<RequireQualifiedAccess>]
module Foo94 =
    let foo: Foo94 = Foo94.Foo Foo93.foo
