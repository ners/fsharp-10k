namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo860 = Foo of Foo859 | Bar

[<RequireQualifiedAccess>]
module Foo860 =
    let foo: Foo860 = Foo860.Foo Foo859.foo
