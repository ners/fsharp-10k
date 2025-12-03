namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7497 = Foo of Foo7496 | Bar

[<RequireQualifiedAccess>]
module Foo7497 =
    let foo: Foo7497 = Foo7497.Foo Foo7496.foo
