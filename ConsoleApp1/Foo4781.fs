namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4781 = Foo of Foo4780 | Bar

[<RequireQualifiedAccess>]
module Foo4781 =
    let foo: Foo4781 = Foo4781.Foo Foo4780.foo
