namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4049 = Foo of Foo4048 | Bar

[<RequireQualifiedAccess>]
module Foo4049 =
    let foo: Foo4049 = Foo4049.Foo Foo4048.foo
