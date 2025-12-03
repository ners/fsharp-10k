namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7613 = Foo of Foo7612 | Bar

[<RequireQualifiedAccess>]
module Foo7613 =
    let foo: Foo7613 = Foo7613.Foo Foo7612.foo
