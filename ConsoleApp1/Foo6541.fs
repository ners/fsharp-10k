namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6541 = Foo of Foo6540 | Bar

[<RequireQualifiedAccess>]
module Foo6541 =
    let foo: Foo6541 = Foo6541.Foo Foo6540.foo
