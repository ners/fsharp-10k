namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4016 = Foo of Foo4015 | Bar

[<RequireQualifiedAccess>]
module Foo4016 =
    let foo: Foo4016 = Foo4016.Foo Foo4015.foo
