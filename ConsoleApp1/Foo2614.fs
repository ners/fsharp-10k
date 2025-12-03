namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2614 = Foo of Foo2613 | Bar

[<RequireQualifiedAccess>]
module Foo2614 =
    let foo: Foo2614 = Foo2614.Foo Foo2613.foo
