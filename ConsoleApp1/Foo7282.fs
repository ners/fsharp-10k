namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7282 = Foo of Foo7281 | Bar

[<RequireQualifiedAccess>]
module Foo7282 =
    let foo: Foo7282 = Foo7282.Foo Foo7281.foo
