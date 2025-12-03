namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2724 = Foo of Foo2723 | Bar

[<RequireQualifiedAccess>]
module Foo2724 =
    let foo: Foo2724 = Foo2724.Foo Foo2723.foo
