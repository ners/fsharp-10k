namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo979 = Foo of Foo978 | Bar

[<RequireQualifiedAccess>]
module Foo979 =
    let foo: Foo979 = Foo979.Foo Foo978.foo
