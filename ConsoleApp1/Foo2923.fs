namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2923 = Foo of Foo2922 | Bar

[<RequireQualifiedAccess>]
module Foo2923 =
    let foo: Foo2923 = Foo2923.Foo Foo2922.foo
