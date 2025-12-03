namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7661 = Foo of Foo7660 | Bar

[<RequireQualifiedAccess>]
module Foo7661 =
    let foo: Foo7661 = Foo7661.Foo Foo7660.foo
