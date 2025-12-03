namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4014 = Foo of Foo4013 | Bar

[<RequireQualifiedAccess>]
module Foo4014 =
    let foo: Foo4014 = Foo4014.Foo Foo4013.foo
