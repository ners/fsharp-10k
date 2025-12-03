namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2704 = Foo of Foo2703 | Bar

[<RequireQualifiedAccess>]
module Foo2704 =
    let foo: Foo2704 = Foo2704.Foo Foo2703.foo
