namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9757 = Foo of Foo9756 | Bar

[<RequireQualifiedAccess>]
module Foo9757 =
    let foo: Foo9757 = Foo9757.Foo Foo9756.foo
