namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4658 = Foo of Foo4657 | Bar

[<RequireQualifiedAccess>]
module Foo4658 =
    let foo: Foo4658 = Foo4658.Foo Foo4657.foo
