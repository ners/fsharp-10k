namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4870 = Foo of Foo4869 | Bar

[<RequireQualifiedAccess>]
module Foo4870 =
    let foo: Foo4870 = Foo4870.Foo Foo4869.foo
