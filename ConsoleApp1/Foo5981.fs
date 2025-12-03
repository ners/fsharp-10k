namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5981 = Foo of Foo5980 | Bar

[<RequireQualifiedAccess>]
module Foo5981 =
    let foo: Foo5981 = Foo5981.Foo Foo5980.foo
