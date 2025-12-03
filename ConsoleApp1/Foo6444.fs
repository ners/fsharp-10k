namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6444 = Foo of Foo6443 | Bar

[<RequireQualifiedAccess>]
module Foo6444 =
    let foo: Foo6444 = Foo6444.Foo Foo6443.foo
