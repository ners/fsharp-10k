namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2196 = Foo of Foo2195 | Bar

[<RequireQualifiedAccess>]
module Foo2196 =
    let foo: Foo2196 = Foo2196.Foo Foo2195.foo
