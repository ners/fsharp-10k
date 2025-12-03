namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9679 = Foo of Foo9678 | Bar

[<RequireQualifiedAccess>]
module Foo9679 =
    let foo: Foo9679 = Foo9679.Foo Foo9678.foo
