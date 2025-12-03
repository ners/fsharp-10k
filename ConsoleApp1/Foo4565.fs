namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4565 = Foo of Foo4564 | Bar

[<RequireQualifiedAccess>]
module Foo4565 =
    let foo: Foo4565 = Foo4565.Foo Foo4564.foo
