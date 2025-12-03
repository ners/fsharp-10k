namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7281 = Foo of Foo7280 | Bar

[<RequireQualifiedAccess>]
module Foo7281 =
    let foo: Foo7281 = Foo7281.Foo Foo7280.foo
