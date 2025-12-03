namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1159 = Foo of Foo1158 | Bar

[<RequireQualifiedAccess>]
module Foo1159 =
    let foo: Foo1159 = Foo1159.Foo Foo1158.foo
