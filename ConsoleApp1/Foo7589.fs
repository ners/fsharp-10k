namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7589 = Foo of Foo7588 | Bar

[<RequireQualifiedAccess>]
module Foo7589 =
    let foo: Foo7589 = Foo7589.Foo Foo7588.foo
