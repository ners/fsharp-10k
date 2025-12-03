namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7170 = Foo of Foo7169 | Bar

[<RequireQualifiedAccess>]
module Foo7170 =
    let foo: Foo7170 = Foo7170.Foo Foo7169.foo
