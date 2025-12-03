namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4737 = Foo of Foo4736 | Bar

[<RequireQualifiedAccess>]
module Foo4737 =
    let foo: Foo4737 = Foo4737.Foo Foo4736.foo
