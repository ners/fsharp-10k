namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4874 = Foo of Foo4873 | Bar

[<RequireQualifiedAccess>]
module Foo4874 =
    let foo: Foo4874 = Foo4874.Foo Foo4873.foo
