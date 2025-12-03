namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3570 = Foo of Foo3569 | Bar

[<RequireQualifiedAccess>]
module Foo3570 =
    let foo: Foo3570 = Foo3570.Foo Foo3569.foo
