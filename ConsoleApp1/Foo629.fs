namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo629 = Foo of Foo628 | Bar

[<RequireQualifiedAccess>]
module Foo629 =
    let foo: Foo629 = Foo629.Foo Foo628.foo
