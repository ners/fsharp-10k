namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7546 = Foo of Foo7545 | Bar

[<RequireQualifiedAccess>]
module Foo7546 =
    let foo: Foo7546 = Foo7546.Foo Foo7545.foo
