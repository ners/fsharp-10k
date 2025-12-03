namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7163 = Foo of Foo7162 | Bar

[<RequireQualifiedAccess>]
module Foo7163 =
    let foo: Foo7163 = Foo7163.Foo Foo7162.foo
