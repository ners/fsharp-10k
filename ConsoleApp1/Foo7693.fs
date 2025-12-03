namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7693 = Foo of Foo7692 | Bar

[<RequireQualifiedAccess>]
module Foo7693 =
    let foo: Foo7693 = Foo7693.Foo Foo7692.foo
