namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4076 = Foo of Foo4075 | Bar

[<RequireQualifiedAccess>]
module Foo4076 =
    let foo: Foo4076 = Foo4076.Foo Foo4075.foo
