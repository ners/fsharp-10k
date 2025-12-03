namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4634 = Foo of Foo4633 | Bar

[<RequireQualifiedAccess>]
module Foo4634 =
    let foo: Foo4634 = Foo4634.Foo Foo4633.foo
