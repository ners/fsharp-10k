namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4991 = Foo of Foo4990 | Bar

[<RequireQualifiedAccess>]
module Foo4991 =
    let foo: Foo4991 = Foo4991.Foo Foo4990.foo
