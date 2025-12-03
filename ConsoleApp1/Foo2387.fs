namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2387 = Foo of Foo2386 | Bar

[<RequireQualifiedAccess>]
module Foo2387 =
    let foo: Foo2387 = Foo2387.Foo Foo2386.foo
