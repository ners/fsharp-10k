namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7615 = Foo of Foo7614 | Bar

[<RequireQualifiedAccess>]
module Foo7615 =
    let foo: Foo7615 = Foo7615.Foo Foo7614.foo
