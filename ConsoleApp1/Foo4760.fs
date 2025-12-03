namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4760 = Foo of Foo4759 | Bar

[<RequireQualifiedAccess>]
module Foo4760 =
    let foo: Foo4760 = Foo4760.Foo Foo4759.foo
