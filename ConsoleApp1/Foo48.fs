namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo48 = Foo of Foo47 | Bar

[<RequireQualifiedAccess>]
module Foo48 =
    let foo: Foo48 = Foo48.Foo Foo47.foo
