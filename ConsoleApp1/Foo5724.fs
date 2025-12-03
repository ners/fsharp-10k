namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5724 = Foo of Foo5723 | Bar

[<RequireQualifiedAccess>]
module Foo5724 =
    let foo: Foo5724 = Foo5724.Foo Foo5723.foo
