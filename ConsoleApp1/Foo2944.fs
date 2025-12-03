namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2944 = Foo of Foo2943 | Bar

[<RequireQualifiedAccess>]
module Foo2944 =
    let foo: Foo2944 = Foo2944.Foo Foo2943.foo
