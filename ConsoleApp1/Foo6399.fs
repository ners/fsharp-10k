namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6399 = Foo of Foo6398 | Bar

[<RequireQualifiedAccess>]
module Foo6399 =
    let foo: Foo6399 = Foo6399.Foo Foo6398.foo
