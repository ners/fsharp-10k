namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7164 = Foo of Foo7163 | Bar

[<RequireQualifiedAccess>]
module Foo7164 =
    let foo: Foo7164 = Foo7164.Foo Foo7163.foo
