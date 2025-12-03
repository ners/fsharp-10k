namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo741 = Foo of Foo740 | Bar

[<RequireQualifiedAccess>]
module Foo741 =
    let foo: Foo741 = Foo741.Foo Foo740.foo
