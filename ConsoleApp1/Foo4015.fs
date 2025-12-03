namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4015 = Foo of Foo4014 | Bar

[<RequireQualifiedAccess>]
module Foo4015 =
    let foo: Foo4015 = Foo4015.Foo Foo4014.foo
