namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1016 = Foo of Foo1015 | Bar

[<RequireQualifiedAccess>]
module Foo1016 =
    let foo: Foo1016 = Foo1016.Foo Foo1015.foo
