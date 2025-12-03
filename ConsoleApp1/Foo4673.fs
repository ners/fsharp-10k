namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4673 = Foo of Foo4672 | Bar

[<RequireQualifiedAccess>]
module Foo4673 =
    let foo: Foo4673 = Foo4673.Foo Foo4672.foo
