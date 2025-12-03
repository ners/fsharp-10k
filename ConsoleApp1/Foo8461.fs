namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8461 = Foo of Foo8460 | Bar

[<RequireQualifiedAccess>]
module Foo8461 =
    let foo: Foo8461 = Foo8461.Foo Foo8460.foo
