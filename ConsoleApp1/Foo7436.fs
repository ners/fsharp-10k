namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7436 = Foo of Foo7435 | Bar

[<RequireQualifiedAccess>]
module Foo7436 =
    let foo: Foo7436 = Foo7436.Foo Foo7435.foo
