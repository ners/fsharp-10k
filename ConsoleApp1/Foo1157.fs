namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1157 = Foo of Foo1156 | Bar

[<RequireQualifiedAccess>]
module Foo1157 =
    let foo: Foo1157 = Foo1157.Foo Foo1156.foo
