namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7162 = Foo of Foo7161 | Bar

[<RequireQualifiedAccess>]
module Foo7162 =
    let foo: Foo7162 = Foo7162.Foo Foo7161.foo
