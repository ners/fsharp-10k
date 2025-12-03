namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4694 = Foo of Foo4693 | Bar

[<RequireQualifiedAccess>]
module Foo4694 =
    let foo: Foo4694 = Foo4694.Foo Foo4693.foo
