namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2945 = Foo of Foo2944 | Bar

[<RequireQualifiedAccess>]
module Foo2945 =
    let foo: Foo2945 = Foo2945.Foo Foo2944.foo
