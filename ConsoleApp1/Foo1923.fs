namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1923 = Foo of Foo1922 | Bar

[<RequireQualifiedAccess>]
module Foo1923 =
    let foo: Foo1923 = Foo1923.Foo Foo1922.foo
