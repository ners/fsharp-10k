namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1445 = Foo of Foo1444 | Bar

[<RequireQualifiedAccess>]
module Foo1445 =
    let foo: Foo1445 = Foo1445.Foo Foo1444.foo
