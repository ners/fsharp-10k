namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo698 = Foo of Foo697 | Bar

[<RequireQualifiedAccess>]
module Foo698 =
    let foo: Foo698 = Foo698.Foo Foo697.foo
