namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo768 = Foo of Foo767 | Bar

[<RequireQualifiedAccess>]
module Foo768 =
    let foo: Foo768 = Foo768.Foo Foo767.foo
