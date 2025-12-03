namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4875 = Foo of Foo4874 | Bar

[<RequireQualifiedAccess>]
module Foo4875 =
    let foo: Foo4875 = Foo4875.Foo Foo4874.foo
