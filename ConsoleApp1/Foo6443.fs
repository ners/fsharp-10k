namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6443 = Foo of Foo6442 | Bar

[<RequireQualifiedAccess>]
module Foo6443 =
    let foo: Foo6443 = Foo6443.Foo Foo6442.foo
