namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2939 = Foo of Foo2938 | Bar

[<RequireQualifiedAccess>]
module Foo2939 =
    let foo: Foo2939 = Foo2939.Foo Foo2938.foo
