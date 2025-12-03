namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2907 = Foo of Foo2906 | Bar

[<RequireQualifiedAccess>]
module Foo2907 =
    let foo: Foo2907 = Foo2907.Foo Foo2906.foo
