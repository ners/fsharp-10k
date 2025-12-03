namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1066 = Foo of Foo1065 | Bar

[<RequireQualifiedAccess>]
module Foo1066 =
    let foo: Foo1066 = Foo1066.Foo Foo1065.foo
