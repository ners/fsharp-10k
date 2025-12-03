namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5069 = Foo of Foo5068 | Bar

[<RequireQualifiedAccess>]
module Foo5069 =
    let foo: Foo5069 = Foo5069.Foo Foo5068.foo
