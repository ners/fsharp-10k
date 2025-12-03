namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4892 = Foo of Foo4891 | Bar

[<RequireQualifiedAccess>]
module Foo4892 =
    let foo: Foo4892 = Foo4892.Foo Foo4891.foo
