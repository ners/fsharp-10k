namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9428 = Foo of Foo9427 | Bar

[<RequireQualifiedAccess>]
module Foo9428 =
    let foo: Foo9428 = Foo9428.Foo Foo9427.foo
