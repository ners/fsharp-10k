namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4635 = Foo of Foo4634 | Bar

[<RequireQualifiedAccess>]
module Foo4635 =
    let foo: Foo4635 = Foo4635.Foo Foo4634.foo
