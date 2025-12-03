namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7496 = Foo of Foo7495 | Bar

[<RequireQualifiedAccess>]
module Foo7496 =
    let foo: Foo7496 = Foo7496.Foo Foo7495.foo
