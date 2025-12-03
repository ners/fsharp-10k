namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo116 = Foo of Foo115 | Bar

[<RequireQualifiedAccess>]
module Foo116 =
    let foo: Foo116 = Foo116.Foo Foo115.foo
