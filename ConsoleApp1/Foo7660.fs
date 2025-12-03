namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7660 = Foo of Foo7659 | Bar

[<RequireQualifiedAccess>]
module Foo7660 =
    let foo: Foo7660 = Foo7660.Foo Foo7659.foo
