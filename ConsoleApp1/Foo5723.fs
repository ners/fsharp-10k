namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5723 = Foo of Foo5722 | Bar

[<RequireQualifiedAccess>]
module Foo5723 =
    let foo: Foo5723 = Foo5723.Foo Foo5722.foo
