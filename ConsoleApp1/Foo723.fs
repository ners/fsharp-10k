namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo723 = Foo of Foo722 | Bar

[<RequireQualifiedAccess>]
module Foo723 =
    let foo: Foo723 = Foo723.Foo Foo722.foo
