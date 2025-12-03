namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4900 = Foo of Foo4899 | Bar

[<RequireQualifiedAccess>]
module Foo4900 =
    let foo: Foo4900 = Foo4900.Foo Foo4899.foo
