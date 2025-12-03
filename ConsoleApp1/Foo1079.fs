namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1079 = Foo of Foo1078 | Bar

[<RequireQualifiedAccess>]
module Foo1079 =
    let foo: Foo1079 = Foo1079.Foo Foo1078.foo
