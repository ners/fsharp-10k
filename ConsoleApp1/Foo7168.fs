namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7168 = Foo of Foo7167 | Bar

[<RequireQualifiedAccess>]
module Foo7168 =
    let foo: Foo7168 = Foo7168.Foo Foo7167.foo
