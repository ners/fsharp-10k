namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4736 = Foo of Foo4735 | Bar

[<RequireQualifiedAccess>]
module Foo4736 =
    let foo: Foo4736 = Foo4736.Foo Foo4735.foo
