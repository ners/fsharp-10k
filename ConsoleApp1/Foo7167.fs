namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7167 = Foo of Foo7166 | Bar

[<RequireQualifiedAccess>]
module Foo7167 =
    let foo: Foo7167 = Foo7167.Foo Foo7166.foo
