namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7431 = Foo of Foo7430 | Bar

[<RequireQualifiedAccess>]
module Foo7431 =
    let foo: Foo7431 = Foo7431.Foo Foo7430.foo
