namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo424 = Foo of Foo423 | Bar

[<RequireQualifiedAccess>]
module Foo424 =
    let foo: Foo424 = Foo424.Foo Foo423.foo
