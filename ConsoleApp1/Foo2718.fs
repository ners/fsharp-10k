namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2718 = Foo of Foo2717 | Bar

[<RequireQualifiedAccess>]
module Foo2718 =
    let foo: Foo2718 = Foo2718.Foo Foo2717.foo
