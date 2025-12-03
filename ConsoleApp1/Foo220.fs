namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo220 = Foo of Foo219 | Bar

[<RequireQualifiedAccess>]
module Foo220 =
    let foo: Foo220 = Foo220.Foo Foo219.foo
