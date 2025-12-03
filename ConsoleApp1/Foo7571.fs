namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7571 = Foo of Foo7570 | Bar

[<RequireQualifiedAccess>]
module Foo7571 =
    let foo: Foo7571 = Foo7571.Foo Foo7570.foo
