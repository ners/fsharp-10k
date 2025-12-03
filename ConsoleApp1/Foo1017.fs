namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1017 = Foo of Foo1016 | Bar

[<RequireQualifiedAccess>]
module Foo1017 =
    let foo: Foo1017 = Foo1017.Foo Foo1016.foo
