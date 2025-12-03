namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9386 = Foo of Foo9385 | Bar

[<RequireQualifiedAccess>]
module Foo9386 =
    let foo: Foo9386 = Foo9386.Foo Foo9385.foo
