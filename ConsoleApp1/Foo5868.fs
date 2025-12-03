namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5868 = Foo of Foo5867 | Bar

[<RequireQualifiedAccess>]
module Foo5868 =
    let foo: Foo5868 = Foo5868.Foo Foo5867.foo
