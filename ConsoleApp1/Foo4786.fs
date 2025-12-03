namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4786 = Foo of Foo4785 | Bar

[<RequireQualifiedAccess>]
module Foo4786 =
    let foo: Foo4786 = Foo4786.Foo Foo4785.foo
