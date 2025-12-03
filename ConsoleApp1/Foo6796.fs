namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6796 = Foo of Foo6795 | Bar

[<RequireQualifiedAccess>]
module Foo6796 =
    let foo: Foo6796 = Foo6796.Foo Foo6795.foo
