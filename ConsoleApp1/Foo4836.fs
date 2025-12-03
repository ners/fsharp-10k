namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4836 = Foo of Foo4835 | Bar

[<RequireQualifiedAccess>]
module Foo4836 =
    let foo: Foo4836 = Foo4836.Foo Foo4835.foo
