namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7699 = Foo of Foo7698 | Bar

[<RequireQualifiedAccess>]
module Foo7699 =
    let foo: Foo7699 = Foo7699.Foo Foo7698.foo
