namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4893 = Foo of Foo4892 | Bar

[<RequireQualifiedAccess>]
module Foo4893 =
    let foo: Foo4893 = Foo4893.Foo Foo4892.foo
