namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7142 = Foo of Foo7141 | Bar

[<RequireQualifiedAccess>]
module Foo7142 =
    let foo: Foo7142 = Foo7142.Foo Foo7141.foo
