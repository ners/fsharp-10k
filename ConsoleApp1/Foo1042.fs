namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1042 = Foo of Foo1041 | Bar

[<RequireQualifiedAccess>]
module Foo1042 =
    let foo: Foo1042 = Foo1042.Foo Foo1041.foo
