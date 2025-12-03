namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2723 = Foo of Foo2722 | Bar

[<RequireQualifiedAccess>]
module Foo2723 =
    let foo: Foo2723 = Foo2723.Foo Foo2722.foo
