namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1053 = Foo of Foo1052 | Bar

[<RequireQualifiedAccess>]
module Foo1053 =
    let foo: Foo1053 = Foo1053.Foo Foo1052.foo
