namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6642 = Foo of Foo6641 | Bar

[<RequireQualifiedAccess>]
module Foo6642 =
    let foo: Foo6642 = Foo6642.Foo Foo6641.foo
