namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5956 = Foo of Foo5955 | Bar

[<RequireQualifiedAccess>]
module Foo5956 =
    let foo: Foo5956 = Foo5956.Foo Foo5955.foo
