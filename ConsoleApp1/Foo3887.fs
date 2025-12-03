namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3887 = Foo of Foo3886 | Bar

[<RequireQualifiedAccess>]
module Foo3887 =
    let foo: Foo3887 = Foo3887.Foo Foo3886.foo
