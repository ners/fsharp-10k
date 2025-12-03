namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1132 = Foo of Foo1131 | Bar

[<RequireQualifiedAccess>]
module Foo1132 =
    let foo: Foo1132 = Foo1132.Foo Foo1131.foo
