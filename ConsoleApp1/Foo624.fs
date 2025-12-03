namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo624 = Foo of Foo623 | Bar

[<RequireQualifiedAccess>]
module Foo624 =
    let foo: Foo624 = Foo624.Foo Foo623.foo
