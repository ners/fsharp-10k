namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5865 = Foo of Foo5864 | Bar

[<RequireQualifiedAccess>]
module Foo5865 =
    let foo: Foo5865 = Foo5865.Foo Foo5864.foo
