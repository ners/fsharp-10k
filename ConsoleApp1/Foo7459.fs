namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7459 = Foo of Foo7458 | Bar

[<RequireQualifiedAccess>]
module Foo7459 =
    let foo: Foo7459 = Foo7459.Foo Foo7458.foo
