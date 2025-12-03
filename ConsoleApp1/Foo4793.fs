namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4793 = Foo of Foo4792 | Bar

[<RequireQualifiedAccess>]
module Foo4793 =
    let foo: Foo4793 = Foo4793.Foo Foo4792.foo
