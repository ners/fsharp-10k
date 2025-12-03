namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6795 = Foo of Foo6794 | Bar

[<RequireQualifiedAccess>]
module Foo6795 =
    let foo: Foo6795 = Foo6795.Foo Foo6794.foo
