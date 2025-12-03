namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4830 = Foo of Foo4829 | Bar

[<RequireQualifiedAccess>]
module Foo4830 =
    let foo: Foo4830 = Foo4830.Foo Foo4829.foo
