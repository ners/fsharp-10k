namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1078 = Foo of Foo1077 | Bar

[<RequireQualifiedAccess>]
module Foo1078 =
    let foo: Foo1078 = Foo1078.Foo Foo1077.foo
