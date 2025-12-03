namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2742 = Foo of Foo2741 | Bar

[<RequireQualifiedAccess>]
module Foo2742 =
    let foo: Foo2742 = Foo2742.Foo Foo2741.foo
