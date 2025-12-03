namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2757 = Foo of Foo2756 | Bar

[<RequireQualifiedAccess>]
module Foo2757 =
    let foo: Foo2757 = Foo2757.Foo Foo2756.foo
