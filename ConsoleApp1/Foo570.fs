namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo570 = Foo of Foo569 | Bar

[<RequireQualifiedAccess>]
module Foo570 =
    let foo: Foo570 = Foo570.Foo Foo569.foo
