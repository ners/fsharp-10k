namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4009 = Foo of Foo4008 | Bar

[<RequireQualifiedAccess>]
module Foo4009 =
    let foo: Foo4009 = Foo4009.Foo Foo4008.foo
