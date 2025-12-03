namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo43 = Foo of Foo42 | Bar

[<RequireQualifiedAccess>]
module Foo43 =
    let foo: Foo43 = Foo43.Foo Foo42.foo
