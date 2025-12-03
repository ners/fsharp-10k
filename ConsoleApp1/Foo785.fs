namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo785 = Foo of Foo784 | Bar

[<RequireQualifiedAccess>]
module Foo785 =
    let foo: Foo785 = Foo785.Foo Foo784.foo
