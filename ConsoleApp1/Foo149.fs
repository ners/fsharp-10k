namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo149 = Foo of Foo148 | Bar

[<RequireQualifiedAccess>]
module Foo149 =
    let foo: Foo149 = Foo149.Foo Foo148.foo
