namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4606 = Foo of Foo4605 | Bar

[<RequireQualifiedAccess>]
module Foo4606 =
    let foo: Foo4606 = Foo4606.Foo Foo4605.foo
