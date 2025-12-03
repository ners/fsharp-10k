namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4017 = Foo of Foo4016 | Bar

[<RequireQualifiedAccess>]
module Foo4017 =
    let foo: Foo4017 = Foo4017.Foo Foo4016.foo
