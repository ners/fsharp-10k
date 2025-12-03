namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo279 = Foo of Foo278 | Bar

[<RequireQualifiedAccess>]
module Foo279 =
    let foo: Foo279 = Foo279.Foo Foo278.foo
