namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1983 = Foo of Foo1982 | Bar

[<RequireQualifiedAccess>]
module Foo1983 =
    let foo: Foo1983 = Foo1983.Foo Foo1982.foo
