namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2930 = Foo of Foo2929 | Bar

[<RequireQualifiedAccess>]
module Foo2930 =
    let foo: Foo2930 = Foo2930.Foo Foo2929.foo
