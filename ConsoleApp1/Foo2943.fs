namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2943 = Foo of Foo2942 | Bar

[<RequireQualifiedAccess>]
module Foo2943 =
    let foo: Foo2943 = Foo2943.Foo Foo2942.foo
