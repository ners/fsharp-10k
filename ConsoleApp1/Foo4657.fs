namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4657 = Foo of Foo4656 | Bar

[<RequireQualifiedAccess>]
module Foo4657 =
    let foo: Foo4657 = Foo4657.Foo Foo4656.foo
