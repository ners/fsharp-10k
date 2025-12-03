namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo699 = Foo of Foo698 | Bar

[<RequireQualifiedAccess>]
module Foo699 =
    let foo: Foo699 = Foo699.Foo Foo698.foo
