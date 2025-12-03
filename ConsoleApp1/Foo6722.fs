namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6722 = Foo of Foo6721 | Bar

[<RequireQualifiedAccess>]
module Foo6722 =
    let foo: Foo6722 = Foo6722.Foo Foo6721.foo
