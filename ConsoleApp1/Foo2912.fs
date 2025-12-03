namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2912 = Foo of Foo2911 | Bar

[<RequireQualifiedAccess>]
module Foo2912 =
    let foo: Foo2912 = Foo2912.Foo Foo2911.foo
