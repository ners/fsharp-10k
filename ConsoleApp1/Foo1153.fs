namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1153 = Foo of Foo1152 | Bar

[<RequireQualifiedAccess>]
module Foo1153 =
    let foo: Foo1153 = Foo1153.Foo Foo1152.foo
