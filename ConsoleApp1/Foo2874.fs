namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2874 = Foo of Foo2873 | Bar

[<RequireQualifiedAccess>]
module Foo2874 =
    let foo: Foo2874 = Foo2874.Foo Foo2873.foo
