namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo571 = Foo of Foo570 | Bar

[<RequireQualifiedAccess>]
module Foo571 =
    let foo: Foo571 = Foo571.Foo Foo570.foo
