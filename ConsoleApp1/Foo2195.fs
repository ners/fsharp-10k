namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2195 = Foo of Foo2194 | Bar

[<RequireQualifiedAccess>]
module Foo2195 =
    let foo: Foo2195 = Foo2195.Foo Foo2194.foo
