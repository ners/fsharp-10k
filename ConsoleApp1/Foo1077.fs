namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1077 = Foo of Foo1076 | Bar

[<RequireQualifiedAccess>]
module Foo1077 =
    let foo: Foo1077 = Foo1077.Foo Foo1076.foo
