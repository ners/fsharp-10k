namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3874 = Foo of Foo3873 | Bar

[<RequireQualifiedAccess>]
module Foo3874 =
    let foo: Foo3874 = Foo3874.Foo Foo3873.foo
