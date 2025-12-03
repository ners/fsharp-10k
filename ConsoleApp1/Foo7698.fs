namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7698 = Foo of Foo7697 | Bar

[<RequireQualifiedAccess>]
module Foo7698 =
    let foo: Foo7698 = Foo7698.Foo Foo7697.foo
