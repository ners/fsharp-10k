namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo859 = Foo of Foo858 | Bar

[<RequireQualifiedAccess>]
module Foo859 =
    let foo: Foo859 = Foo859.Foo Foo858.foo
